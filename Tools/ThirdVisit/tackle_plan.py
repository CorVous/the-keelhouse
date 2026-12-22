"""Build immutable face exclusions from the original TackleBefore dump. No Unity writes."""
from pathlib import Path
import numpy as np, hashlib, subprocess
T=Path(__file__).resolve().parent
O=T/'Output'
import csv
def geo(key,stage="First"):
 p=O/("Tackle"+stage)
 f=next(r[1] for r in csv.reader((p/"Manifest.tsv").open(encoding='utf-8-sig'),delimiter="\t") if r[0]==key)
 with open(p/f,'rb') as a:
  n,m=np.fromfile(a,'i',2)
  v,t=np.fromfile(a,'f',n*6).reshape(2,n,3)
  ncol=np.fromfile(a,'i',1)[0]
  color=np.fromfile(a,'B',ncol*4).reshape(-1,4)
  ids=np.fromfile(a,'i',m).reshape(-1,3)
 return v.astype(float),t.astype(float),color,ids
c=np.array([1664.988,94.3475,-1292.23])
w=np.array([417.5,155.6,-1479])
def quads(v,ix):
 pts=v[ix]
 starts=np.flatnonzero((pts[:-1,0]==pts[1:,0]).all(-1)&(pts[:-1,2]==pts[1:,1]).all(-1))
 keys={}
 for j in starts:
  q=pts[j].tolist()+[pts[j+1,2].tolist()]
  k=tuple(sorted(map(tuple,q)))
  if k in keys: yield keys[k],j
  keys[k]=j

def plan(no,v,n,col,ix):
 drop=set()
 if no in (11,25):
  step,a,b,j,h=(184,30,40,160,172) if no==11 else (84,13,16,76,80)
  assert len(ix)==28*step
  for k in range(0,len(ix),step):
   points=v[ix[k+a:k+b]].reshape(-1,3)
   tip=np.unique(v[ix[k+j:k+h]].reshape(-1,3),axis=0)
   center=tip.mean(axis=0)
   axis=n[ix[k+a,0]]
   assert (col[ix[k+j:k+h]]==[243,171,72,255]).all()
   assert (col[ix[k+a:k+b]]==[53,78,82,255]).all()
   # The inscribed circle of even a pentagonal .91 m cap exceeds .73 m.
   radii=np.linalg.norm(tip-center,axis=1)
   assert (radii.max()<.911 and np.sum(radii>.909)>=5)
   assert np.max(abs((tip-center)@axis))<.001
   assert np.max(abs((points-center)@axis))<.001
   assert np.max(np.linalg.norm(points-center,axis=1))<.328
   drop.update(range(k+a,k+b))
 else:
  def tri(j):return tuple(sorted(map(tuple,v[ix[j]].tolist())))
  seen=set()
  for i,j in quads(v,ix):
   if {i,i+1,j,j+1}&drop:continue
   q=v[[*ix[i],ix[i+1,2]]]
   if len(np.unique(q,axis=0))<4:continue
   l=np.roll(q,-1,axis=0)-q
   h=np.cross(l,np.roll(l,-1,axis=0))
   if min(h@h[0])<=0:continue
   if abs((q[3]-q[0])@h[0])/np.linalg.norm(h[0])>.0003:continue
   q2=v[[*ix[j],ix[j+1,2]]]
   l=np.roll(q2,-1,axis=0)-q2
   h=np.cross(l,np.roll(l,-1,axis=0))
   if min(h@h[0])<=0:continue
   drop.update([j,j+1])
  for i in range(len(ix)):
   if i in drop:continue
   key=tri(i)
   if key in seen:drop.add(i)
   seen.add(key)
 return sorted(drop)
def records():
 rows=list(csv.reader((O/'TackleBefore/Items.tsv').open(encoding='utf-8-sig'),delimiter='\t'))
 for no in (3,8,11,25,42,43):
  r=rows[no]
  assert int(r[2])==no
  yield no,r[4],r[6],geo(r[4],'Before')
if __name__=='__main__':
 lines=[]
 for no,name,path,data in records():
  digest=hashlib.sha256(Path(path).read_bytes()).hexdigest()
  assert digest in subprocess.check_output(['git','cat-file','-p','e1134ccb:'+path]).decode()
  drop=plan(no,*data) if no!=3 else []
  lines.append('\t'.join([name,path,digest,str(len(data[3])),','.join(map(str,drop)) or '-']))
  print(name,len(data[3]),len(drop))
 (T/'TacklePlan.tsv').write_text('\n'.join(lines)+'\n',encoding='utf-8')

