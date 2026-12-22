"""Refit the three recovery elbows and the planked sole of Cormorant."""
from pathlib import Path
import numpy as np,sys,csv,subprocess,hashlib
O=Path(__file__).resolve().parent/'Output'
def read(f):
 b=f.read_bytes()
 n,k=map(int,np.frombuffer(b,'<i',2))
 if len(b)==8+n*12+k*4:return np.frombuffer(b,'<f',3*n,8).reshape(-1,3),None,None,np.frombuffer(b,'<i',k,8+n*12).reshape(-1,3),None
 uv=np.frombuffer(b,"<f",-1,8+n*28+k*4).reshape(-1,4)
 v=np.frombuffer(b,'<f',3*n,8).reshape(-1,3)
 normal=np.frombuffer(b,'<f',3*n,8+n*12).reshape(-1,3)
 c=np.frombuffer(b,'B',4*n,8+n*24).reshape(-1,4)
 idx=np.frombuffer(b,'<i',k,8+n*28).reshape(-1,3)
 return v,normal,c,idx,uv



def rows(d,n):
 return list(csv.reader((d/(n+'.tsv')).open(encoding='utf-8-sig'),delimiter='\t'))
before=O/'BightBefore'
mode=sys.argv[1]
pilot=mode=='test'
target=O/('BightTest' if pilot else 'BightPlan')
target.mkdir(exist_ok=True)
meshes=rows(before,'Mesh')
assert len(meshes)==14
if mode in ('test','plan','check'):
 for path in set(r[4] for r in meshes):
  assert hashlib.sha256(Path(path).read_bytes()).hexdigest() in subprocess.check_output(['git','show','23ea59d2:'+path]).decode(),path
def get(folder,i):
 return read(folder/f'P{i}.bin')
def put(i,v,n,c,f,u):
 assert len(v)<65535 and np.isfinite(v).all() and 0<=f.min() and f.max()<len(v)
 with (target/f'P{i}.bin').open('wb') as b:
  for buf,typ in [([len(v),f.size],'<i'),(v,'<f'),(n,'<f'),(c,'u1'),(f,'<i'),(u,'<f')]:
   if buf is not None:np.asarray(buf,dtype=typ).tofile(b)
def norm(v):
 return v/np.maximum(np.linalg.norm(v,axis=-1,keepdims=True),1e-10)
def surface(v,f):
 a,b,c=v[f].transpose(1,0,2)
 return np.cross(b-a,c-a)
def boat(i):
 v,n,c,f,u=get(before,i)
 cut=f[696:].min()
 assert f[:696].max()<cut
 # Keep all cabin, furniture, gunwale rails and footing blocks after the old boarding beam.
 seats=v.copy()
 x=v[:,0]-1160;s=-3417-v[:,2]
 for j in range(8):
  d=33.45+j*2.22;y=v[:,1]-(50.8-.22*(d-22))
  ix=(abs(s-d)<.9)&(abs(x)>.68)&(abs(x)<2.3)&(y>-.005)&(y<.54)&(np.arange(len(x))>=cut)
  assert ix.sum()==(240 if i==12 else 114)*(1 if j in [2,3] else 2) and (ix[f].any(1)==ix[f].all(1)).all()
  if j==0:
   seats[ix,0]+=np.sign(x[ix])*(.026+.226*(s[ix]-d+.881)+.115*(1.269-abs(x[ix]))/.573)
  if j==7:
   seats[ix,0]+=np.sign(x[ix])*(.018+.18*(d+.881-s[ix]))
  floor=50.8-.22*(s-22)
  feet=ix&(y<.01)
  seats[feet,1]=floor[feet]-.008
  box=ix&(y>.09)&(y<.12)
  seats[box,1]=np.maximum(seats[box,1],floor[box]+.045)
  # The gunmetal legs mortise 16 mm into the seat, without crossing its top.
  seats[ix&(y>.48)&(y<.5),1]-=.057
 adj=(seats!=v).any(axis=1)
 z=surface(seats,f);agg=np.zeros_like(v)
 for j in range(3):np.add.at(agg,f[:,j],norm(z))
 n=n.copy();adj&=np.linalg.norm(agg,axis=1)>.001;n[adj]=norm(agg)[adj]
 v=seats
 vs=v[cut:].tolist();ns=n[cut:].tolist();cs=c[cut:].tolist();tri=(f[696:]-cut).tolist()
 def pt(x,s,h=0):return [1160+x,50.8-.22*(s-22)+h,-3417-s]
 def face(q,col):
  a=len(vs);r=np.array(q)
  normal=norm(np.cross(r[1]-r[0],r[2]-r[0]))
  vs.extend(q);ns.extend([normal]*4);cs.extend([col]*4)
  tri.extend([[a,a+1,a+2],[a,a+2,a+3]])
 oak=[151,103,73,255]; joint=[55,37,27,255]; end=[100,66,56,255]; brass=[189,131,67,255]
 # Original plank widths and the tapered ends of the launch are measured from the sole.
 band=np.where((c[f[:680,0],:3]==oak[:3]).all(1))[0][::2]
 assert len(band)==26
 for k in band:
  q=v[f[k]].astype(float);a,b=round(-3417-q[0,2],2),round(-3417-q[2,2],2)
  w0=q[1,0]-1160;w1=q[2,0]-1160
  gate=a>=37 and b<=40
  last=1.49 if gate else 99.
  x0=-w0;x1=-w1
  def top(x,y,col):
   nonlocal x0,x1
   face([pt(x0,a),pt(x,a),pt(y,b),pt(x1,b)],col)
   x0,x1=x,y
  for j in range(-6,7):
   x=.369*j
   if abs(x)+.02>min(w0,w1) or x+.014>last+.0001:continue
   top(x,x,oak);top(x+.014,x+.014,joint)
  if not gate:top(w0,w1,oak)
  face([pt(-w0,a,-.139),pt(-w1,b,-.139),pt(w1,b,-.139),pt(w0,a,-.139)],end)
  for sign in (-1,1):
   if gate and sign==1:continue
   quad=[pt(sign*w0,a),pt(sign*w0,a,-.139),pt(sign*w1,b,-.139),pt(sign*w1,b)]
   face(quad if sign>0 else quad[::-1],end)
 # Shallow bridge over the protruding frame heads. The sole ends at the last flush caulk seam.
 rails=[(1.49,0),(1.67,.012),(2.08,.083),(2.24,.096),(2.43,.096),(2.455,.096),(2.74,.096),(2.765,.096),(2.90,.09),(3.64,.014),(3.87,0)]
 for j,((x,h),(y,z)) in enumerate(zip(rails,rails[1:])):
  def at(s):return pt(x,s,h),pt(y,s,z),pt(x,s,-.139),pt(y,s,-.139)
  a,b,c0,d=at(37);e,g,k,l=at(40)
  face([a,b,g,e],brass if j in (4,6) else end)
  face([c0,k,l,d],end)
  # Below the lip where it meets the existing deck the matching sole closes the side.
  for s,w in [(37,2.539),(40,2.799)]:
   h0,h1=pt(x,s,h),pt(y,s,z)
   h2,h3=pt(y,s,0),pt(x,s,0)
   if x==1.49:
    if s==37:h3=pt(x,s,-.001)
    else:h3=pt(x,s,-.001)
   if y==3.87:h2=pt(y,s,-.001)
   face([h0,h1,h2,h3] if s==40 else [h3,h2,h1,h0],end)
   if y>w:
    q=[pt(max(x,w),s,0),pt(y,s,0),pt(y,s,-.139),pt(max(x,w),s,-.139)]
    face(q if s==40 else q[::-1],end)
 # no vertical face against the pier cheek
 put(i,np.array(vs),np.array(ns),np.array(cs),np.array(tri),u)
def elbow(i):
 a,n,c,k,u=get(before,i)
 v=a.astype(float).copy();f=k.copy()
 if n is not None:n=n.copy()
 tide=i>=7
 slab=i in (0,1,5,7,11)
 changed=np.zeros(len(a),bool)
 strips=[]
 for tide in ([False,True] if i==5 else [tide]):
  L=8 if tide else 5
  W=4.11 if tide else 3.61
  left=9.61-W
  half=1.44
  X=half*L/np.hypot(L,W);D=half*W/np.hypot(L,W)
  for side in ([1] if tide or pilot else [1,-1]):
   if pilot and tide:continue
   sg=1 if tide or side<0 else -1
   s0=197 if tide else 94
   x=(a[:,0].astype(float)-1160)*side
   d=(-3417-a[:,2].astype(float)-s0)*sg
   base=50.8-.22*(s0-22)-7.83
   height=a[:,1]-base
   inside=(x>left+.19)&(x<11.35)&(d>-1.75)&(d<L-.18)&(abs(height)<3.2)
   if slab:
    t=np.clip(height/(-.22*sg*L),0,1)
    t=np.where(abs(height+(.46 if tide else .467))<.002,0,t)
    t=np.rint(t*12)/12
    z=(x-9.61)/(X*(1-t)+half*t)
    assert abs(z[inside]).max()<1.001
    z=np.rint(z*6)/6
    dx=(9.61+z*half-x)
    dd=(t*L-(1-t)*z*half-d)
   else:
    # Map the rail centrelines and frame tips to the new mitre.
    out=np.where((d<0)&(x<9.61)| (x>=9.61),1.,-1.)
    cx=9.61+X*out
    t=np.clip((d+D*out)/(L+D*out),0,1)
    t=np.where((x<cx-.26)|(t<.041),0,t)
    along=np.clip((x-left)/(cx-left),0,1)
    along=np.where((along>.90)|(t>0),1,along)
    dx=out*(half-X)*(1-t)*along
    dd=-out*(half-D)*(1-t)*along
   v[inside,0]+=side*dx[inside];v[inside,2]-=sg*dd[inside]
   changed|=inside
   if slab and i!=1:
    q=np.where(inside[f].any(axis=1)&(n[f[:,0],1]>.84)&(d[f].max(axis=1)>L-.1))[0]
    assert len(q)==2,(i,q)
    strips.append(q[0])
 if n is not None and changed.any():
  ns=np.zeros_like(v);r=norm(surface(v,k))
  for j in range(3):np.add.at(ns,k[:,j],r)
  r=norm(ns)
  use=changed&(np.linalg.norm(r,axis=1)>.5)
  n[use]=r[use]
 # Sample the timber sheet on the same bilinear grid used by the graded walking mesh.
 for start in sorted(strips,reverse=True):
  quad=[*f[start],f[start+1,2]]
  assert (f[start+1,:2]==f[start,[0,2]]).all()
  m=12;l=np.linspace(0,1,m+1)
  y,x=np.meshgrid(l,l,indexing='ij')
  weights=np.stack([(1-x)*(1-y),x*(1-y),x*y,(1-x)*y],axis=-1).reshape(-1,4)
  verts=weights@v[quad]
  ix=np.arange((m+1)**2).reshape(m+1,m+1)
  aa=ix[:-1,:-1].flatten()
  elems=np.vstack([np.stack([aa,aa+1,aa+m+2],1),np.stack([aa,aa+m+2,aa+m+1],1)])
  normals=norm(surface(verts,elems))
  agg=np.zeros_like(verts)
  for j in range(3):np.add.at(agg,elems[:,j],normals)
  f=np.concatenate([f[:start],elems+len(v),f[start+2:]])
  v=np.vstack([v,verts]);n=np.vstack([n,norm(agg)])
  c=np.vstack([c,np.rint(weights@c[quad])])
  if len(u):u=np.vstack([u,weights@u[quad]])
 put(i,v,n,c,f,u)
if mode in ('test','plan'):
 for i in range(12):elbow(i)
 for i in (12,13):boat(i)

if mode in ('check','saved'):
 d=O/('BightSaved' if mode=='saved' else 'BightTrial')
 table=['Profile\tBeforeTriangles\tNowTriangles']
 for i in range(14):
  f=f'P{i}.bin'
  assert (target/f).read_bytes()==(d/f).read_bytes(),i
  a,_,_,old,_=get(before,i)
  v,n,c,j,u=get(d,i)
  table.append(f'{i}\t{len(old)}\t{len(j)}')
  assert np.isfinite(v).all() and np.linalg.norm(surface(v,j),axis=1).min()>.00001
  if i!=1:assert np.linalg.norm(n[j],axis=2).min()>.85
  if i<12:
   mask=np.any(a!=v[:len(a)],axis=1)
   moved=a[mask]
   x=abs(moved[:,0]-1160);s=-3417-moved[:,2]
   assert ((x>5.5)&(x<11.4)&((abs(s-94)<5)|(abs(s-197)<8))).all()
  if i in (12,13):
   # Count the feet of both seats at each row. Fourteen seats in all.
   floor=50.8-.22*(-3439-v[:,2])
   feet=(abs(v[:,1]-floor+.008)<.00015)&(abs(v[:,0]-1160)>.64)
   rows_found=set()
   for x,y,z in v[feet]:
    s=-3417-z
    j0=round((s-33.45)/2.22)
    r=s-33.45-2.22*j0
    assert abs(abs(r)-.637)<.08,(s,j0)
    rows_found.add((j0,int(x>1160),int(r>0)))
   assert len(rows_found)==28, (i,rows_found)
  if i in (0,7):
   batch=get(d,5)
   assert set(map(tuple,v))<=set(map(tuple,batch[0]))
   mesh=get(d,{0:1,7:11}[i])[0]
   delta=np.sqrt(((v[len(a):,None,:]-mesh[None,:,:])**2).sum(-1).min(1))
   assert delta.max()<.00025
   print('Deck/collision max vertex distance',i,delta.max())
   def signatures(v,n,c,f,u):return set(map(bytes,np.ascontiguousarray(np.hstack([v,n,c,u])[f]+0.0).reshape(len(f),-1)))
   assert signatures(v,n,c,j,u)<=signatures(*batch)
  if i==4:
   bv,bn,bc,bf,_=get(d,6)
   assert set(map(bytes,v[j]))<=set(map(bytes,bv[bf]))
 w=rows(d,'Walk');old=rows(before,'Walk')
 assert len(w)==len(old)==104 and [r[:4] for r in w]==[r[:4] for r in old]
 assert all(a==b for a,b in zip(old,w) if a[0].startswith(('Ring','Gauge')))
 for a in [old,w]:
  print('walks, moves, lost, stalls, deflected walks, max advance',len(a),sum(int(r[3]) for r in a),sum(int(r[4]) for r in a),sum(int(r[5]) for r in a),sum(float(r[6])>0 for r in a),max(float(r[7]) for r in a))
 assert all(max(map(float,r[4:7]))==0 and float(r[7])<.027 for r in w)
 g=rows(d,'Ground')
 assert len(g)==10602 and all(r[3]=='1' for r in g)
 h=np.array(rows(d,'Ends'),float)
 assert len(h)==11211 and (h[:,2]>0).all() and abs(h[:,3]).max()<.0961
 assert rows(d,'Gates')==rows(before,'Gates')
 for name in ('Ground','Ends','Walk','Gates','Joints','Drifts'):
  assert rows(d,name)==rows(O/'BightTrial',name)
 (d/'Checked.tsv').write_text('\n'.join(table)+'\n')
 print('All profiles match.')

