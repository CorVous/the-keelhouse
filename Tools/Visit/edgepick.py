"""Screen both the PhysX margin and the visible geometry on the open side."""
from survey import *
import math
rooms={}
def use(path):
 if '/' not in path:return False
 root,name=path.split('/',1)
 if re.search('gate leaf|valve|railway|table|lamp post|roof|suspension|column|thrust|clamps|casing|islands|shale|corbel|frame|caisson wall|arch webs|tide staff|lift|truss|coral hammers high|dressing|arms|weather room mast|reef yard|headstock|crown|girder|cable|ballast|Lido Azure',path,re.I):return
 if root not in rooms:rooms[root]=[]
 return True
edges=list(csv.reader(open(to/'edges.tsv',encoding='utf-8-sig'),delimiter='\t'))
idx=[i for i,r in enumerate(edges) if use(r[0])]
def vectors(i):
 a=edges[i];p=np.array(a[1:4],float);z=np.array([float(a[4]),0,float(a[5])]);x=np.cross([0,1,0],z)
 return p,x,z
pts=np.array([vectors(i)[0] for i in idx]);zs=np.array([vectors(i)[2] for i in idx]);xs=np.array([vectors(i)[1] for i in idx])
center=pts-zs*.68+[0,1.08,0]
bad=np.zeros(len(idx),bool)
near=np.zeros(len(idx),int)
if __name__=='__main__':
 for r,v,t in items():
  if not len(t) or 'mist' in r['path'].lower() or 'haze' in r['path'].lower():continue
  lo=v.min(0);hi=v.max(0)
  if hi[2]<-1602 or lo[2]>1752 or lo[1]>251 or hi[1]<-.3:continue
  take=np.where((~bad)&(hi[0]>center[:,0]-1.2)&(lo[0]<center[:,0]+1.2)&(hi[2]>center[:,2]-1.2)&(lo[2]<center[:,2]+1.2)&(hi[1]>center[:,1]-1.22)&(lo[1]<center[:,1]+1.32))[0]
  if not len(take):continue
  tri=v[t];mi=tri.min(1);ma=tri.max(1)
  for k in take:
   c=center[k]
   good=(ma[:,0]>c[0]-1.2)&(mi[:,0]<c[0]+1.2)&(ma[:,2]>c[2]-1.2)&(mi[:,2]<c[2]+1.2)&(ma[:,1]>c[1]-1.21)&(mi[:,1]<c[1]+1.35)
   if not good.any():continue
   sample=tri[good]-pts[k]
   local=sample@np.stack([xs[k],[0,1,0],zs[k]],1)
   a=local.min(1);b=local.max(1)
   def intersects(u,v):return ((b>u)&(a<v)).all(1).any()
   if intersects([-.64,.03,-1.2],[.64,2.4,-.29]) or intersects([-.2,.02,-.49],[.2,1.28,-.18]) or intersects([-.24,1.22,-.3],[.24,1.69,1.2]):
    bad[k]=True;continue
   if intersects([-.28,.19,-.18],[.28,1.18,.33]):near[k]=1
 result=[]
 for k,i in enumerate(idx):
  if bad[k]:continue
  a=edges[i];result.append([i,near[k],*a])
 with open(to/'clear.tsv','w',encoding='utf-8',newline='') as dest:csv.writer(dest,delimiter='\t',lineterminator='\n').writerows(result)
 print(len(result),'clear from',len(idx));print(collections.Counter(r[2].split('/')[0] for r in result))


