"""Keep the first draw of each coincident panel in the reduced loft."""
from pathlib import Path
from tackle_plan import plan,T,O
import numpy as np,hashlib,subprocess,csv
s=O/'ShoalStock'
r=next(a for a in csv.reader((s/'Models.tsv').open(encoding='utf-8-sig'),delimiter='\t') if a[3]=='Gossamer Reach Slings Drafting tables')
with (s/r[4]).open('rb') as a:
 n,m=np.fromfile(a,'i',2)
 v,norm=np.fromfile(a,'f',n*6).reshape(2,n,3)
 color=np.fromfile(a,'B',4*np.fromfile(a,'i',1)[0]).reshape(-1,4)
 ix=np.fromfile(a,'i',m).reshape(-1,3)
v=v.astype(float)
drop=plan(0,v,norm,color,ix)
remaining=np.delete(ix,drop,axis=0)
assert len(ix)==460 and len(drop)==158 and not plan(0,v,norm,color,remaining)
assert {tuple(x) for x in v[ix.ravel()]}=={tuple(x) for x in v[remaining.ravel()]}
kept={tuple(sorted(map(tuple,v[t]))) for t in remaining}
exact=[j for j in drop if tuple(sorted(map(tuple,v[ix[j]]))) in kept]
others=set(drop)-set(exact)
assert len(exact)==130 and len(others)==28
# Every remaining discarded triangle lies in a planar convex quad with both replacement triangles present.
for j in others:
 ok=False
 for k in (j-1,j+1):
  if k not in others:continue
  pts=set(map(tuple,v[ix[[j,k]].ravel()]))
  if len(pts)!=4:continue
  match=[f for f in kept if set(f)<=pts]
  if len(match)!=2 or set(match[0])|set(match[1])!=pts:continue
  def area(t):return np.linalg.norm(np.cross(t[1]-t[0],t[2]-t[0]))
  old=sum(area(v[ix[h]]) for h in (j,k))
  new=sum(area(np.asarray(f)) for f in match)
  if abs(old-new)>1e-7:continue
  ok=True
 assert ok,j
digest=hashlib.sha256(Path(r[13]).read_bytes()).hexdigest()
assert digest in subprocess.check_output(['git','cat-file','-p','65a4c43b:'+r[13]]).decode()
(T/'ShoalPlan.tsv').write_text('\t'.join([r[3],r[13],digest,','.join(map(str,drop))])+'\n',encoding='utf8')
print('Exact',len(exact),'alternate',len(others))

