"""Check the actual saved models, reference strip and renderer-selected switches."""
from heelspan_models import *
import shutil
P=T/'Evidence'/'Heelspan'
def rows(stage,key):
 return list(csv.reader((O/('Heelspan'+stage)/(key+'.tsv')).open(encoding='utf-8-sig'),delimiter='\t'))
def archive(stage,keys,images=()):
 d=P/stage;d.mkdir(exist_ok=True,parents=True)
 for file in [i+'.tsv' for i in keys.split()]+[i+'.jpg' for i in images]:
  shutil.copyfile(O/('Heelspan'+stage)/file,d/file)
def world(key):
 v,_,_,t=geo(key,'Check')
 return (v+location(key)).astype('f').astype(float)[t]
def contact(tri,p,q):
 # Compare welded coordinates including duplicates that have hard normals.
 def near(p):return (np.max(abs(tri-p),axis=2)<.001).any(axis=1)
 keep=tri[near(p)&near(q)]
 return keep
def seams():
 for k,prefix in enumerate(['','Reach ','Gossamer Reach ','Long view ']):
  for a,y,part in [(85,25,'Oil'),(210,5,'Oil'),(265,25,'Upper'),(390,45,'Upper')]:
   r=world(prefix+('1468' if k==3 else 'Heel '+part+' run'))
   d=world(prefix+('1469' if k==3 else 'Heel deck '+str(y)))
   for s,t in [(y,y),(y-.443,y-.480)]:
    u,v=[H(i,27.55,s) for i in [a,a+5]]
    h,j=[H(i,31,t) for i in [a,a+5]]
    A=contact(r,u,v);B=contact(r,h,j);C=contact(d,h,j)
    assert len(A)>=2 and len(B)>=1 and len(C)>=1,(k,a,len(A),len(B),len(C))
    for surface in (A,B,C):
     good=surface[np.ptp(surface[:,:,1],axis=1)<.04]
     assert len(good)>=(2 if surface is A else 1)
    for p,q in [(u,h),(v,j)]:
     edges=contact(r,p,q)
     assert len(edges)>=2 and np.ptp(edges[:,:,1])>.4
 print('16 landings with connected top, underside and full-height outer faces')
def audit():
 parts=rows("Parts","Parts")
 changed={r[0] for r in parts}
 assert len(changed)==12 and len(set(r[1] for r in parts))==4
 saved={r[0]:r for r in rows('Check','Manifest')}
 assert len(saved)==len(catalog)==26 and saved.keys()==catalog.keys()
 for key,old in catalog.items():
  new=saved[key]
  assert old[4:13]==new[4:13] and old[14:]==new[14:]
  if key in changed:
   assert all(np.array_equal(x,y) for x,y in zip(geo(key,'Check'),make(key))),key
  else:
   assert (O/'HeelspanScan'/old[1]).read_bytes()==(O/'HeelspanCheck'/new[1]).read_bytes()
 seams()
 for name in 'Shape Shots Swaps Views Support Groups Levels'.split():
  assert rows('Trial',name)==rows('Set',name)==rows('Check',name),name
 for name in 'Views Support Groups Levels'.split():assert rows('Before',name)==rows('Check',name),name
 assert [r[:7]+r[8:] for r in rows('Before','Items')]==[r[:7]+r[8:] for r in rows('Check','Items')]
 rays=np.array([r[2:] for r in rows('Check','Support')],float)
 assert rays[:,0].sum()==61152 and not rays[:,1:3].any()
 first=rows('Before','Shots')
 last=rows('Check','Shots')
 assert len(first)==len(last)==688 and all(x[:5]==y[:5] and x[11]==y[11] and int(y[12])==0 for x,y in zip(first,last))
 assert sum(int(x[7]) for x in last)==114
 assert all(x==y for x,y in zip(first,last) if x[0][4]=='0')
 assert rows('Look','Transitions')==rows('Saved','Transitions')
 before=rows('Range','Transitions')
 after=rows('Saved','Transitions')
 assert len(before)==len(after)==248 and all(x[:6]==y[:6] and x[7]==y[7] for x,y in zip(before,after))
 assert sum('Walk' in x[1] and x[5]=='0' for x in after)==56
 print('Missing, extra pixels at automatic distance before and after',*[np.array([r[8:] for r in table],int).sum(0) for table in (before,after)])
 print('Projected, depth ties, colour order, mask order, strip pixels, uncovered',*[np.array([[r[i] for i in [5,6,7,9,11,12]] for r in table],np.int64).sum(0) for table in (first,last)])
 archive('Scan','Manifest')
 for stage in ['Oil','Parts']:archive(stage,'Parts')
 for stage in ['Range','LookFirst','LookSecond','Look','Saved']:archive(stage,'Groups Levels Transitions'+(' Shape' if stage.startswith('Look') else ''))
 for stage in ['Before','Pilot','First','Second','Trial','Set','Check']:
  images='Top0 Top1 Top2 Top3 Bottom0 Bottom1 Bottom2 Bottom3 Upper45Climb0 Upper45Climb3 Upper45Climb6 Upper45Under Oil5Climb3 Oil25Under'.split() if stage in ('Before','Check') else []
  archive(stage,'Groups Levels Items Shots Support Swaps Views'+(' Shape' if stage not in ('Before','Check') else '')+(' Manifest Shape' if stage=='Check' else ''),images)
 print('Heelspan checks passed')
if __name__=='__main__':audit()

