"""Verify the terminal faces independently of two-sided screen coverage."""
from heelstop_models import *
import shutil
P=T/'Evidence'/'HeelStop'
def rows(stage,k):
 return list(csv.reader((O/('HeelStop'+stage)/(k+'.tsv')).open(encoding='utf-8-sig'),delimiter='\t'))
def deck(stage,k):
 return list(csv.reader((O/('Heelspan'+stage)/(k+'.tsv')).open(encoding='utf-8-sig'),delimiter='\t'))
def saved(key):
 # Read back Unity's reimported binary rather than trusting generated positions.
 root=O/'HeelStopCheck'
 file=next(r[1] for r in rows('Check','Manifest') if r[0]==key)
 with (root/file).open('rb') as f:
  n,m=np.fromfile(f,'i',2)
  v,w=np.fromfile(f,'f',n*6).reshape(2,n,3)
  k=np.fromfile(f,'i',1)[0]
  c=np.fromfile(f,'B',k*4).reshape(-1,4)
  t=np.fromfile(f,'i',m).reshape(-1,3)
  assert not f.read()
 return v,w,c,t
def checkplane(v,t,part,angle,y,sign):
 # Find a pair of triangles on the outer cut. Independently test interior
 # points against the two projected triangles in radial/height space.
 a=np.radians(angle)
 d=np.array([np.cos(a),0,np.sin(a)])
 u=sign*np.array([-np.sin(a),0,np.cos(a)])
 p=v-[125.,y,-3250.]
 r=p@d;h=p[:,1]
 inside=(np.abs(p@u)<.001)&(r>24.449)&(r<27.551)&(h<.001)&(h>-.444)
 ids=t[inside[t].all(axis=1)]
 assert len(ids)==2,(part,angle,len(ids))
 pts=np.c_[r,h][ids]
 samples=np.array([(x,z) for x in np.linspace(24.46,27.54,57) for z in np.linspace(-.441,-.002,13)])
 def covers(q):
  b=(samples-q[0])@np.linalg.inv(q[1:]-q[0])
  return (b.min(1)>=-1e-6)&(b.sum(1)<=1.000001)
 assert (covers(pts[0])|covers(pts[1])).all(),(part,angle)
 if not part.startswith(('Gossamer','Long')):
  for x,y,z in p[ids]:assert np.cross(y-x,z-x)@u>1.36
 return len(samples)
def verify():
 keys={r[0] for r in rows('Parts','Parts')}
 before={r[0]:r for r in deck('Check','Manifest')}
 current={r[0]:r for r in rows('Check','Manifest')}
 assert len(keys)==4 and len(current)==26 and current.keys()==before.keys()
 for k,row in current.items():
  assert row[4:]==before[k][4:],k
  if k in keys:
   assert all(np.array_equal(a,b) for a,b in zip(saved(k),caps(k)))
   vo,no,co,to=load_run(k)
   v,n,c,t=saved(k)
   def faces(v,n,c,t):
    return {(v[j].astype('f').tobytes(),n[j].astype('f').tobytes(),c[j].tobytes()) for j in t}
   assert faces(vo,no,co,to)==faces(v,n,c,t[:-4])
  else:
   assert (O/'HeelStopCheck'/row[1]).read_bytes()==(O/'HeelspanCheck'/before[k][1]).read_bytes()
 samples=0
 for side in [-1,1]:
  for prefix in ('','Reach ','Gossamer Reach ','Long view '):
   k=prefix+('1468' if prefix=='Long view ' else 'Heel '+('Oil' if side<0 else 'Upper')+' run')
   v,n,c,t=saved(k)
   v=(v+location(k)).astype('f').astype(float)
   a=85 if side<0 else 265
   samples+=checkplane(v,t,k,a,25,-1)+checkplane(v,t,k,a+130,25+20*side,1)
 print('16 cap profiles, samples',samples)
 for k in 'Shape Shots Views Swaps Groups Levels Support Ends'.split():
  assert rows('Trial',k)==rows('Set',k)==rows('Check',k),k
 assert rows('Check','Support')==deck('Check','Support')==rows('Before','Support')
 ends=np.array([r[2:] for r in rows('Check','Ends')],float)
 assert len(ends)==4 and ends[:,0].sum()==2332 and not ends[:,1].any() and ends[:,2].max()<.00025
 assert sum(int(r[3]) for r in rows('Before','Ends'))==2332
 old={r[0]:r for r in deck('Check','Shots')+rows('Before','Shots')}
 new={r[0]:r for r in rows('Check','Shots')}
 first={r[0]:r for r in rows('First','Shots')}
 assert len(old)==len(new)==len(first)==768
 for k,v in new.items():
  assert old[k][:5]==v[:5] and v[9]=='0' and v[12]=='0' and v[10]==first[k][10] and v[7]==first[k][7]
 for tag,d in [('old',old),('capped',first),('final',new)]:
  print(tag,'ties, colour, misses',np.array([[r[i] for i in [6,7,12]] for r in d.values()],int).sum(0))
 print('increases',[(k,v[7]) for k,v in new.items() if int(v[7])>int(old[k][7])])
 b=deck('Saved','Transitions');a=rows('Saved','Transitions')
 assert len(a)==len(b)==248 and all(x[:6]==y[:6] for x,y in zip(b,a))
 print('auto changes',sum(x!=y for x,y in zip(b,a)),'missing and excess',np.array([r[8:] for r in a],int).sum(0))
 for stage in ['Pilot','Oil','FirstParts','Parts','Before','First','Trial','Set','Check','Saved']:
  p=O/('HeelStop'+stage);dest=P/stage;dest.mkdir(exist_ok=True,parents=True)
  for f in p.iterdir():
   if f.suffix=='.tsv' or (stage in ['Before','Check','Pilot'] and f.suffix=='.jpg' and (f.stem.endswith(('Stop','End0L1','End3L0')) or f.stem in ['Upper45Climb3','Upper45Under'])):
    shutil.copyfile(f,dest/f.name)
 print('Verified')
if __name__=='__main__':verify()

