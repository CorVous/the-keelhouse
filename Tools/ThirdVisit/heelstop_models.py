"""Close only the outward-facing free ends of Heel runs, with the existing boundary ring."""
from heelspan_models import *
def load_run(key):
 return geo(key,'Check')
def caps(key):
 v,n,c,t=load_run(key)
 j=begin(v,n,t,24.45,27.55)
 assert len(j)==26 and len(v)==len(n)==len(c)
 for i,sign in ((j[0],-1),(j[-1],1)):
  a,b=t[i:i+2]
  u,w=(a[0],a[1]) if sign<0 else (b[2],b[1])
  corners=np.unique(v[t[i:i+8].ravel()],axis=0)
  def upper(x):
   z=corners[np.linalg.norm(corners-x-Y*.443,axis=1)<.0001]
   assert len(z)==1
   return z[0]
  ring=np.array([v[u],v[w],upper(v[w]),upper(v[u])])
  outward=np.cross(Y,ring[1]-ring[0])*(-sign)
  if np.cross(ring[1]-ring[0],Y)@outward<0:ring=ring[::-1]
  normal=unit(np.cross(ring[1]-ring[0],ring[3]-ring[0]))
  assert normal@(ring.mean(0)-corners.mean(0))>.8
  assert not ((abs((v[t]-ring.mean(0))@normal)<.002).all(axis=1)&(abs(v[t] - ring.mean(0)).max(axis=(1,2))<1.6)&(v[t,1].min(axis=1)<ring[:,1].max()-.001)).any()
  k=len(v)
  v=np.vstack((v,ring));n=np.vstack((n,np.tile(normal,(4,1))))
  c=np.vstack((c,np.tile(c[t[i+2,0]],(4,1))))
  t=np.vstack((t,np.array([[0,1,2],[0,2,3]],np.int32)+k))
 # Remove only aligned, equal-colour post copies. Opposed internal rail ends stay paired.
 seen=set();keep=[]
 for i,row in enumerate(t):
  sig=(v[row].tobytes(),n[row].tobytes(),c[row].tobytes())
  if sig not in seen:keep.append(i)
  seen.add(sig)
 assert len(t)-len(keep)==(16 if key.startswith('Reach') else 40)
 return v.astype('f'),n.astype('f'),c,t[keep]

def plan(phase):
 root=O/('HeelStopOil' if phase=='Oil' else 'HeelStopParts')
 root.mkdir(exist_ok=True)
 lines=[]
 saved={r[0]:r for r in csv.reader((O/'HeelspanCheck/Manifest.tsv').open(encoding='utf-8-sig'),delimiter='\t')}
 for key in ('Heel Oil run','Reach Heel Oil run','Heel Upper run','Reach Heel Upper run'):
  if phase=='Oil' and 'Upper' in key:continue
  v,n,c,ix=caps(key)
  path=saved[key][5];digest=hashlib.sha256(Path(path).read_bytes()).hexdigest()
  assert digest in subprocess.check_output(['git','cat-file','-p','c032c3d0:'+path]).decode()
  binary=root/(str(len(lines))+'.bin')
  with binary.open('wb') as wr:
   for a in [np.array([len(v),ix.size],'i'),v,n,c,ix]:a.tofile(wr)
  lines.append([key,path,digest,binary.name,hashlib.sha256(binary.read_bytes()).hexdigest(),saved[key][3],len(ix)])
 with (root/'Parts.tsv').open('w',encoding='utf-8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(lines)
if __name__=='__main__':plan(sys.argv[1])

