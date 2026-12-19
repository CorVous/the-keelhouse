from pathlib import Path
import numpy as np, collections
O=Path('Tools/ThirdVisit/Output')
data=np.fromfile(O/'coast.bin',dtype=[('pt','<f4',3),('col','u1',4)]).reshape(-1,3)
meshes={}
offset=0
for row in (O/'CoastGeo.tsv').read_text().splitlines():
 name,m,n,*_=row.split('\t'); n=int(n)
 meshes[name]=data[offset:offset+n]; offset+=n
assert offset==len(data)
def colors(mesh):return [bytes(x[:3]).hex() for x in mesh['col'][:,0]]
loc=np.loadtxt(O/'CoastStations.tsv')

def overlap(a,b):
 # Face normals and edge cross products, including in-plane axes for coplanar triangles.
 a,b=a.astype(float),b.astype(float)
 ea,eb=np.roll(a,-1,axis=1)-a,np.roll(b,-1,axis=1)-b
 na,nb=np.cross(ea[:,0],ea[:,1]),np.cross(eb[:,0],eb[:,1])
 out=(np.linalg.norm(na,axis=1)>1e-8)&(np.linalg.norm(nb,axis=1)>1e-8)
 axes=[na,nb]
 for i in range(3):
  axes+=[np.cross(na,ea[:,i]),np.cross(nb,eb[:,i])]
  axes.extend(np.cross(ea[:,i],eb[:,j]) for j in range(3))
 for v in axes:
  x=np.einsum('nij,nj->ni',a,v);y=np.einsum('nij,nj->ni',b,v)
  out&=(x.max(1)>=y.min(1)-1e-9)&(y.max(1)>=x.min(1)-1e-9)
 return out
st=[];block=[]
for key,m in meshes.items():
 if not key.startswith('support'):continue
 a=m['pt'];st.append(a)
 assert set(colors(m))<={'af4828','263c4a','d9793b'}
 for i,j,x,y,z,rx,ry in loc:
  v=a.reshape(-1,3)
  group=v[abs(v[:,2]-z)<1.08]
  if len(group)==0:continue
  def near(target):return round(np.linalg.norm(group-target,axis=1).min(),4)
  block.append([key,int(i),int(j),round(z,3),len(group),near([x,y-.78,z]),near([x,y-32.78,z]),near([rx,ry-32,z]),near([rx,ry,z]),near([rx,ry-49,z])])
st=np.concatenate(st)
lo=st.min(1);hi=st.max(1)
results=[];pairs=[]
for name,m in list(meshes.items())[21:]:
 target=m['pt'];low=target.min(1);high=target.max(1)
 ids=np.where(((hi>=low.min(0))&(lo<=high.max(0))).all(1))[0]
 left=[];right=[]
 for idx in ids:
  test=np.flatnonzero((low[:,2]<=hi[idx,2])&(high[:,2]>=lo[idx,2])&(low[:,1]<=hi[idx,1])&(high[:,1]>=lo[idx,1])&(low[:,0]<=hi[idx,0])&(high[:,0]>=lo[idx,0]))
  left.extend([idx]*len(test));right.extend(test.tolist())
 count=0
 if left:
  flags=overlap(st[left],target[right]);count=int(sum(flags))
  for i in np.flatnonzero(flags):
   pairs.append([name,left[i],right[i],bytes(m['col'][right[i],0,:3]).hex()])
 results.append([name,len(m),len(ids),len(left),count])
def save(name,rows):
 (O/name).write_text(''.join('\t'.join(map(str,r))+'\n' for r in rows),encoding='utf8')
save('CoastOverlaps.tsv',results)
save('CoastSupports.tsv',block)
save('CoastHits.tsv',pairs)
print(len(block),len(st),len(results),len(pairs))
print([(r[0],r[-1])for r in results if r[-1]])
print(np.max(np.array([b[5:] for b in block]),axis=0))

