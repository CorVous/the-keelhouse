"""Test visual contact in lane volumes and local planes between nearby life fittings."""
from pathlib import Path
from collections import Counter
import struct,numpy as np,csv,sys
here=Path('Tools/Visit')
out=here/'Output'
def meshes(path):
 with open(path,'rb') as f:
  def read(fmt):
   fmt='<'+fmt
   return struct.unpack(fmt,f.read(struct.calcsize(fmt)))
  for _ in range(read('i')[0]):
   label=f.read(read('B')[0]).decode()
   pos=read('3f')
   n,k=read('ii')
   v=np.frombuffer(f.read(n*12),'<f4').reshape(-1,3)+pos
   f.read(n*3)
   t=np.frombuffer(f.read(k*2),'<u2').reshape(-1,3)
   yield label,v,t
  assert not f.read()
def clip(q,n,h):
 r=[]
 for a,b in zip(q[-1:]+q[:-1],q):
  u=a[n]-h;v=b[n]-h
  if (u>0)!=(v>0):r.append(a+(b-a)*(u/(u-v)))
  if v<=0:r.append(b)
 return r
def spans(tri):
 lo=tri.min((0,1));hi=tri.max((0,1))
 for i in np.where(((hi>amin)&(lo<amax)).all(1))[0]:
  r=tri-origins[i]
  verts=np.stack([r@side[i],r[:,:,1]-(r@fwd[i])*slopes[i],r@fwd[i]],-1)
  reach=np.array([.23,.81,length[i]*.5])
  keep=((verts.max(1)>-reach)&(verts.min(1)<reach)).all(1)
  for v in verts[keep]:
   q=list(v)
   for j,h in enumerate(reach):
    q=clip(q,j,h)
    if not q:break
    q=clip([-p for p in q],j,h)
    if not q:break
    q=[-p for p in q]
   if q:
    yield rows[i][-1];break
if __name__=='__main__':
 rows=list(csv.reader(open(out/'lanes.tsv',encoding='utf8'),delimiter='\t'))[1:]
 a,b=np.array([r[3:9] for r in rows],float).reshape(-1,2,3).transpose(1,0,2)
 amin=np.minimum(a,b)+[-.23,.22,-.23];amax=np.maximum(a,b)+[.23,1.84,.23]
 origins=(a+b)*.5+[0,1.03,0]
 fwd=(b-a)*[1,0,1];length=np.linalg.norm(fwd,axis=1)
 slopes=(b-a)[:,1]/length;fwd/=length[:,None];side=np.cross(fwd,[0,1,0])
 counts=Counter();labels=[];ranges=[];bounds=[];hits=[]
 for tag in ['HeightLife','EndsLife','LinesLife','ShoreLife','Visit']:
  for name,v,t in meshes(here.parent/tag/('Freight.bin' if tag=='Visit' else 'Life.bin')):
   p=v[t];counts[tag]+=1
   for lane in set(spans(p)):hits.append((tag,name,lane))
   labels.append((tag,name));ranges.append(p)
   bounds.append(np.array([v.min(0),v.max(0)]))
 print(counts,'walk volume contacts',len(hits),hits[:15])
 low,high=np.array(bounds).transpose(1,0,2)
 a,b=np.where(np.triu(((high[:,None]>low[None,:])&(low[:,None]<high[None,:])).all(2),1))
 pairs=[]
 for i,j in zip(a,b):
  if labels[i][0]==labels[j][0]=='Visit':continue
  u,v=ranges[i],ranges[j];lo=v.min(1);hi=v.max(1)
  active=u[((u.max(1)>low[j])&(u.min(1)<high[j])).all(1)]
  for face in active:
   if ((face.max(0)>lo)&(face.min(0)<hi)).all(1).any():
    pairs.append((labels[i],labels[j]));break
 print('pairs with triangle bounds overlapping',len(pairs),pairs[:8])

