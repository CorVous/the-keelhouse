from pathlib import Path
import numpy as np,sys
O=Path(__file__).resolve().parent/'Output'
dt=np.dtype([('p','<3f4'),('n','<3f4'),('c','4u1')])
def src(i,tag='SeatStart'):
 with open(O/tag/f'{i}.bin','rb') as f:
  n,l=np.fromfile(f,'<i4',2)
  v=np.fromfile(f,dt,n)
  t=np.fromfile(f,'<i4',l).reshape(-1,3)
 return v,t
y=np.array([0.,1.,0.])
def cables(i):
 v,t=src(i);p=v['p'].astype(float);color=v['c']
 good=(color[t[:,0],:3]==[52,67,75]).all(1)
 tri=p[t]
 draw=good&(np.ptp(tri[:,:,1],axis=1)>30)
 for idx in np.split(np.where(draw)[0],np.where(np.diff(np.where(draw)[0])>1)[0]+1):
  if not idx.size:continue
  x=tri[idx]
  a=np.unique(x.reshape(-1,3),axis=0)
  a=a[a[:,1].argsort()]
  if not 6<=len(a)<=22:continue
  lo,hi=np.split(a,2);yield idx[0],lo.mean(0),hi.mean(0),len(lo)

def unit(x):return x/np.linalg.norm(x)
def face(points,col):
 q=np.array(points)
 normal=unit(np.cross(q[1]-q[0],q[2]-q[0]))
 k=len(points)
 assert np.isfinite(normal).all() and np.max(abs((q-q[0])@normal))<.000001
 start=len(V)
 V.extend(points);N.extend([normal]*k);C.extend([list(bytes.fromhex(col+'ff'))]*k)
 for i in range(1,k-1):T.append([start,start+i,start+i+1])
def prism(origin,A,B,contour,h,col):
 # polygon is counterclockwise in the plane A,B
 w=np.cross(A,B)
 ends=[[origin+A*x+B*z+w*u for x,z in contour] for u in [-h,h]]
 a,b=ends
 for i in range(len(a)):face([a[i-1],a[i],b[i],b[i-1]],col)
 face(a[::-1],col);face(b,col)
def pin(center,axis,start,end,r,col,n=10,phase=0.):
 axis=unit(axis)
 x=unit(np.cross(axis,np.array([.0,1.,0.]) if abs(axis[1])<.95 else np.array([1.,0.,0.])))
 z=np.cross(axis,x)
 outline=[(r*np.cos(a),r*np.sin(a)) for a in np.arange(n)*np.pi*2/n+phase]
 prism(center+axis*(start+end)/2,x,z,outline,(end-start)/2,col)
def box(c,a,b,x0,x1,y0,y1,h,col):prism(c,a,b,[(x0,y0),(x1,y0),(x1,y1),(x0,y1)],h,col)
def joint(a,b,full):
 u=unit(b-a)
 f=unit((b-a)*[1,0,1])
 r=np.cross(f,y)
 h=a+u*(1.92/u[1])
 foot=h-y*.92
 steel='354e52';navy='273b44';oxide='bb6238';lip='da8850';gold='f1bb6a'
 # Mortised bed with clipped corners. Long heel points against pull.
 shape=[(-1.33,-.71),(-1.15,-.89),(.74,-.89),(.92,-.71),(.92,.71),(.74,.89),(-1.15,.89),(-1.33,.71)]
 prism(foot+y*.062,f,r,shape,.134,steel)
 if full:box(foot+y*.196,f,r,-1.139,.711,-.794,.794,.057,lip)
 # Fork cheeks have a straight bearing face and tapered heel.
 outline=[(-1.035,-.745),(.627,-.745),(.427,.091),(.263,.331),(.09,.416),(-.128,.416),(-.353,.283)]
 for side in [-1,1]:
  prism(h+side*r*.553,f,y,outline,.115,oxide)
  pin(h,side*r,.642,.757,.314,navy,12 if full else 6)
  pin(h,side*r,.724,.842,.213,gold,6,np.pi/6)
  if full:
   pin(h,side*r,.826,.869,.108,steel,10)
   pin(h+side*r*.852,y,-.18,.152,.028,lip,6)
   for dz in [-.99,.568]:
    pin(foot+side*r*.655+f*dz,y,.24,.343,.088,navy,6,.16)
 # Closed steel eye and main shaft connect both cheeks.
 pin(h,r,-.708,.708,.237,steel,10 if full else 6)
 pin(h,r,-.38,.38,.457,navy,14 if full else 8)
 pin(h,u,.169,1.02,.375,steel,12 if full else 6)
 pin(h,u,.813,1.082,.412,lip,12 if full else 6)
 if full:
  pin(h,u,.746,.83,.403,gold,12)
  pin(h,u,1.054,1.17,.358,navy,12)
 # A tapered steel hood bears on the post. Leave a narrow bronze crown.
 prism(b,f,y,[(-.69,.912),(.67,.912),(.525,1.163),(.242,1.36),(-.267,1.36),(-.538,1.182)],.696,navy)
 box(b+1.337*y,f,r,-.345,.337,-.74,.74,.063,lip)
 if full:
  for sx in [-1,1]:
   for sz in [-1,1]:pin(b+sx*f*.185+sz*r*.48,y,1.376,1.449,.079,gold,6)
 # The transverse axle picks up both ears of the upper socket.
 for side in [-1,1]:
  prism(b+side*r*.849,f,y,[(-1.19,-.885),(.507,-.885),(.53,.84),(-.591,.87),(-1.19,.113)],.138,oxide)
  pin(b,side*r,.956,1.103,.575,navy,12 if full else 8)
  pin(b,side*r,1.066,1.197,.394,gold,8)
  if full:pin(b,side*r,1.174,1.242,.205,steel,6)
 pin(b,r,-1.025,1.025,.369,steel,8)
 pin(b,-u,.65,1.521,.475,steel,10 if full else 6)
 pin(b,-u,1.38,1.65,.523,lip,10 if full else 6)
 return h,foot,f,r
if __name__=='__main__':
 dest=O/sys.argv[1];dest.mkdir(exist_ok=True)
 pilot=sys.argv[1]=='SeatOne'
 rows=[]
 for i in range(4):
  v,t=src(i)
  V=[];N=[];C=[];T=[]
  found=[item for item in cables(i) if 470<item[1][0]<650 and -1320<item[1][2]<-1058]
  assert len(found)==4
  for k,(j,a,b,n) in enumerate(found):
   if pilot and k!=0:continue
   total=40 if not i else 12
   ids=np.unique(t[j:j+total])
   assert not np.intersect1d(np.delete(t,np.s_[j:j+total],axis=0),ids).size
   lo=ids[v['p'][ids,1]<a[1]+1]
   h,foot,f,r=joint(a,b,i==0 or sys.argv[1]=='SeatTwin')
   v['p'][lo]+=h-a
   head=np.arange(j+total,j+total+(16 if not i else 12))
   ring=t[head];rid=np.unique(ring)
   assert not np.intersect1d(np.delete(t,head,axis=0),rid).size
   assert (v['c'][rid]==[240,170,77,255]).all()
   q=v['p'][rid].astype(float)-b
   qq=-(q[:,0]/.805)[:,None]*r+(q[:,2]/.815)[:,None]*f
   blend=np.clip((q[:,1]+.415)/1.83,0,1)[:,None]
   v['p'][rid]=b+qq*(.874-.178*blend)+y*(-.531+1.612*blend)
   v['c'][rid]=[53,78,82,255]
   for faceid in ring:
    pa,pb,pc=v['p'][faceid].astype(float)
    normal=unit(np.cross(pb-pa,pc-pa))
    v['n'][faceid]=normal
   rows.append([i,k,j,*a,*b,*h,*foot,*f,*r,len(V),len(T)])
  extra=np.empty(len(V),dt);extra['p']=V;extra['c']=C;extra['n']=N
  x=np.vstack([t,np.array(T)+len(v)]).astype('<i4')
  vs=np.concatenate([v,extra])
  assert len(vs)<65535
  with open(dest/f'Add{i}.bin','wb') as stream:
   stream.write(np.array([len(vs),x.size],'<i4').tobytes());stream.write(vs.tobytes());stream.write(x.tobytes())
  print(i,len(vs),len(T),'extra')
 np.savetxt(dest/'Joints.tsv',rows,delimiter='\t',fmt='%.9f')

