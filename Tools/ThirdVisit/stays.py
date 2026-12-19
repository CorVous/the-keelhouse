from pathlib import Path
import numpy as np, collections
O=Path('Tools/ThirdVisit/Output')
data=np.fromfile(O/'stay.bin',dtype=[('pt','<f4',3),('col','u1',4)]).reshape(-1,3)
meshes={}
offset=0
for row in (O/'StayGeo.tsv').read_text().splitlines():
 _,__,name,v,n,*_=row.split('\t'); n=int(n)
 meshes[name]=data[offset:offset+n]; offset+=n
assert offset==len(data)
def colors(mesh):return [bytes(x[:3]).hex() for x in mesh['col'][:,0]]

def sliceX(t,x):
 a=t[(t[:,:,0].min(1)<=x)&(t[:,:,0].max(1)>=x)]
 edges=a[:,[0,1,2,0]]
 p,q=edges[:,:3],edges[:,1:]
 use=(p[:,:,0]!=q[:,:,0])&((p[:,:,0]-x)*(q[:,:,0]-x)<=0)
 p,q=p[use],q[use]
 return p+(q-p)*((x-p[:,0])/(q[:,0]-p[:,0]))[:,None]
def offset(m):
 return m['pt'].astype(float)-[0,575,-2527.774]
lines=[]
for far in [False,True]:
 rope=offset(meshes['Splice - distant strands' if far else 'Splice The long splice'])
 group='Reach Splice ' if far else 'Splice '
 lo,hi=rope[:,:,0].min(1),rope[:,:,0].max(1)
 for k in range(3):
  rack=offset(meshes[group+'Strand combs '+str(k)])
  skip,step,n=(32,88,8) if far else (64,160,16)
  for start in range(skip,len(rack),step):
   a=start+step-n*6
   sill=rack[a:a+n].reshape(-1,3)
   x=sill[:,0].mean(); braid=x>766
   r=rope[(lo<=x+.051)&(hi>=x-.051)]
   pts=np.vstack([sliceX(r,t) for t in [sill[:,0].min(),x,sill[:,0].max()]]+[r.reshape(-1,3)[abs(r.reshape(-1,3)[:,0]-x)<.05]])
   gap=pts[:,1].min()-sill[:,1].max()
   def side(j):
    pin=rack[a+n*(j+3):a+n*(j+4)].reshape(-1,3)
    return pin[:,2].min(),pin[:,2].max()
   clear=[]
   for z,j1,j2 in ([(0,-1,1)] if braid else [(-.118,-2,-1),(0,-1,1),(.118,1,2)]):
    sec=pts[abs(pts[:,2]-z)<(.105 if braid else .059)]
    clear.extend([sec[:,2].min()-side(j1)[1],side(j2)[0]-sec[:,2].max()])
   lines.append([int(far),x,int(braid),min(clear),gap])

assert len(lines)==172
limits=np.array(lines)
assert limits[:,3].min()>.002 and limits[:,4].min()>0 and limits[:,4].max()<.016
def save(name,heading,rows):
 np.savetxt(O/(name+'.tsv'),rows,delimiter='\t',fmt='%.7f',header=heading.replace(' ','\t'),comments='')
save('Reeds','far x laid side_gap_m sill_gap_m',lines)
print('Reeds',len(lines),limits[:,3:].min(0),limits[:,3:].max(0))
results=[]
for far in [0,1]:
 group='Reach Splice ' if far else 'Splice '
 rope=offset(meshes['Splice - distant strands' if far else 'Splice The long splice'])
 m=meshes[group+'Crossing guide rolls']
 v=offset(m); c=np.array(colors(m))
 for x in [505,521,539,555]:
  high=abs(x-530)==9
  drum=v[(c==('bf7948' if high else '354e52'))&(np.abs(v[:,:,0]-x)<.3).all(1)]
  assert len(drum)==(32 if far else 64)
  route=rope[(rope[:,:,0].min(1)<x+.21)&(rope[:,:,0].max(1)>x-.21)]
  measures=[]
  for dx in np.linspace(-.17,.17,171):
    roller=sliceX(drum,x+dx)
    section=sliceX(route,x+dx)
    gaps=[]
    for lane in [-.118,0,.118]:
      r=section[np.abs(section[:,2]-lane)<.056,1]
      gaps.append((min(r)-roller[:,1].max()) if high else (roller[:,1].min()-max(r)))
    measures.append(gaps)
  gap=np.min(measures,axis=0)
  results.append([far,x,*gap])
  assert np.abs(gap).max()<.0006,(x,gap)
print('Roller range',np.array(results)[:,2:].min(),np.array(results)[:,2:].max())
save('RollerGap','far x first_m middle_m last_m',results)
# Recover the actual cylinder ends and compare their axis to both adjoining cable segments.
pre=np.fromfile(O/'stayPre.bin',dtype=data.dtype).reshape(-1,3)
results=[]
for far,name in enumerate(list(meshes)[:2]):
 m=meshes[name]
 old=pre[:len(m)]
 pre=pre[len(m):]
 assert np.array_equal(old['col'],m['col'])
 p=m['pt'].astype(float);before=old['pt'].astype(float)
 same=(p==before).all((1,2))
 for side in [-1,1]:
  for j in range(33):
   def origin(j):return np.array([328+404*j/32,587+68*(j/16-1)**2,-2526+4.91*side])
   base=origin(j)
   delta=before-base
   select=((np.abs(np.abs(delta[:,:,0])-.69)<.001)&(np.linalg.norm(delta[:,:,1:],axis=2)<.90)).all(1)
   assert select.sum()==(20 if far else 40)
   end=np.unique(p[select].reshape(-1,3),axis=0)
   end=end[np.argsort(end[:,0])]
   a,b=[np.mean(e,axis=0) for e in np.split(end,2)]
   axis=(b-a)/np.linalg.norm(b-a)
   assert np.linalg.norm(.5*(a+b)-base)<.00035
   assert abs(np.linalg.norm(b-a)-1.38)<.0003
   ab=axis@(end-base).T
   assert max(abs(abs(ab)-.69))<.0003
   actual=np.degrees(np.arctan2(axis[1],axis[0]))
   spans=[origin(i+1)-origin(i) for i in (j-1,j) if 0<=i<32]
   angles=[np.degrees(np.arctan2(s[1],s[0])) for s in spans]
   assert abs(actual-np.mean(angles))<.01
   same[select]=True
   results.append([far,side,j,actual,max(abs(actual-np.array(angles)))])
 assert same.all()
save('StayAngles','far side index angle_deg chord_deviation_deg',results)
print('Collars',len(results),'max deviation from either adjacent segment',np.max(np.array(results)[:,-1]))

