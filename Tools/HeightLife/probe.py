"""Run from Nightjar. Checks contact against the original SurfaceReview survey."""
import sys,csv
sys.dont_write_bytecode=True
from pathlib import Path
import json,struct,numpy as np, collections
folder=Path('Tools/SurfaceReview/Output')
r={row['path']:row for row in map(json.loads,open(folder/'renderers.jsonl',encoding='utf8'))}
idx={i:row for row in map(json.loads,open(folder/'source.jsonl',encoding='utf8')) for i in row['ids']}
def mesh(name):
 rec=r[name]
 f=open(folder/'source.bin','rb')
 f.seek(idx[rec['id']]['offset'])
 _,n,k=struct.unpack('<iii',f.read(12))
 x=np.frombuffer(f.read(n*12),'<f4').reshape(-1,3)
 a=np.array(rec['matrix']).reshape((3,4))
 return x@a[:,:3].T+a[:,3],np.frombuffer(f.read(k*4),'<u4').reshape(-1,3)
def parts(name,origin=0,basis=np.eye(3)):
 p,t=mesh(name)
 p=(p-origin)@basis.T
 _,m=np.unique(np.round(p,4),axis=0,return_inverse=True)
 m=m.ravel()
 links=list(range(len(p)))
 def root(i):
  while i!=links[i]:i=links[i]
  return i
 for i,j,k in m[t]:
  i=root(i)
  links[root(j)]=links[root(k)]=i
 d=collections.defaultdict(list)
 for i,v in enumerate(p):d[root(m[i])].append(v)
 for b in d.values():
  b=np.array(b);yield (b.min(0)+b.max(0))*.5,np.ptp(b,axis=0)
def show(key,origin=0,basis=np.eye(3),limit=16,pred=lambda p,s:True):
 name=next(n for n in r if n.endswith(key))
 print(name)
 for p,s in sorted(((p,s) for p,s in parts(name,origin,basis) if pred(p,s)),key=lambda a:-np.prod(a[1]))[:limit]:print(' '.join('%.3f'%k for k in [*p,*s]))
if __name__=='__main__':
 for k in sys.argv[1:]:show(k)
