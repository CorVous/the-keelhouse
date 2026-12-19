"""Run from Nightjar. Checks contact against the original SurfaceReview survey."""
import sys,csv
sys.dont_write_bytecode=True
from pathlib import Path
import json,struct,numpy as np
folder=Path(__file__).resolve().parent.parent/'SurfaceReview/Output'
r={row['path']:row for row in map(json.loads,open(folder/'renderers.jsonl',encoding='utf8'))}
idx={i:row for row in map(json.loads,open(folder/'source.jsonl',encoding='utf8')) for i in row['ids']}
def mesh(name):
 rec=r[name]
 f=open(folder/'source.bin','rb')
 f.seek(idx[rec['id']]['offset'])
 _,n,k=struct.unpack('<iii',f.read(12))
 x=np.frombuffer(f.read(n*12),'<f4').reshape(-1,3)
 t=np.frombuffer(f.read(k*4),'<u4').reshape(-1,3)
 f.close()
 a=np.array(rec['matrix']).reshape((3,4))
 return x@a[:,:3].T+a[:,3],t
def rect(name,area=.25):
 p,t=mesh(name)
 a,b,c=p[t].transpose(1,0,2)
 v=np.cross(b-a,c-a);size=np.linalg.norm(v,axis=1)
 for i in np.where((size>area)&(abs(v[:,1])<size*.001))[0]:
  tri=p[t[i]]
  yield (tri.max(0)+tri.min(0))*.5, np.ptp(tri,axis=0),v[i]/size[i]
home=Path(__file__).resolve().parent
trades=[line.split('\t')[0] for line in (home.parent/'Emblems/Trades.tsv').read_text(encoding='utf-8-sig').splitlines()]
def market(i):
 half=-1 if i<16 else 1
 h=half*(-1)**i
 return np.array([9+half*(14.75 if i%2==0 else 26.85)+2.68*h,3.3,211+14*((i//2)%8)+(-1)**i*(3.52+.23*(i%4))]),h


