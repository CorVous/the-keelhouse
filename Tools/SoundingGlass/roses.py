from pathlib import Path
from collections import Counter
import sys, re,struct,math
base=Path('Assets/Nightjar/Keelhouse')
targets={'Yera - compass pier':[(0,5.60,.94)],'Pilo - folded crossing':[(-3.385,2.57,.795),(5,10,.587)]}
def read(data):
 raw=bytes.fromhex(re.search(rb'_typelessdata: ([a-f0-9]+)',data)[1].decode())
 vertices=list(struct.iter_unpack('<6f4s2f',raw))
 tris=list(struct.iter_unpack('<3H',bytes.fromhex(re.search(rb'm_IndexBuffer: ([a-f0-9]+)',data)[1].decode())))
 return vertices,tris
def inside(v,x,z,r):
 return -.0141<v[1]<.0101 and math.hypot(v[0]-x,v[2]-z)<r+.0001
def inspect(data,name,far):
 vs,ts=read(data)
 for x,z,r in targets[name]:
  sel=[t for t in ts if all(inside(vs[i],x,z,r) for i in t)]
  print(name,far,len(sel),Counter((vs[t[0]][6].hex(),round(vs[t[0]][1],4))for t in sel).most_common(16))
  print([vs[i]for t in sel if abs(vs[t[0]][1]-.007)<.0001 for i in t][:2])
def process(fn):
 for path in [base/'Lockwater'/(name+'.asset')for name in targets]+[base/'Across'/'Distance 02.asset']:
  parts=re.split(rb'(?=--- !u!43 )',path.read_bytes())
  for j,d in enumerate(parts[1:],1):
   key=re.search(rb'  m_Name: (.+)',d)[1].decode().strip()
   name=key.removeprefix('Across - ')
   if name in targets:
    parts[j]=fn(d,name,key!=name) or d
  if b''.join(parts)!=path.read_bytes():
   print('Updating',path)
   path.write_bytes(b''.join(parts))
def atlas(name,x,z,r):
 # Reuse the baked enamel chart for both levels. Fit its two orthogonal
 # axes from the old perimeter samples and stay inside its padded edge.
 import subprocess,hashlib
 path=base/'Lockwater'/(name+'.asset')
 ptr=subprocess.check_output(['git','cat-file','blob','f5068681:'+path.as_posix()])
 oid=ptr.split(b'sha256:')[1].splitlines()[0].decode()
 blob=(Path('.git/lfs/objects')/oid[:2]/oid[2:4]/oid).read_bytes()
 assert hashlib.sha256(blob).hexdigest()==oid
 samples=[v for v in read(blob)[0] if inside(v,x,z,r) and v[6].hex()=='17474dff' and v[4]>.99]
 assert len(samples)==36
 axes=[]
 for k in (7,8):
  c=sum(v[k]for v in samples)/36
  a,b=[sum((v[k]-c)*(v[j]-o)for v in samples)/sum((v[j]-o)**2 for v in samples)for j,o in [(0,x),(2,z)]]
  assert max(abs(c+a*(v[0]-x)+b*(v[2]-z)-v[k]) for v in samples)<.00001
  axes.append((c,a,b))
 return lambda v:tuple(c+.90*(a*(v[0]-x)+b*(v[2]-z))for c,a,b in axes)
def rebuild(data,name,far):
 import eye
 vs,ts=read(data)
 old=set()
 for x,z,r in targets[name]:
  sel={j for j,t in enumerate(ts) if all(inside(vs[i],x,z,r) for i in t) and vs[t[0]][6].hex() in ('d69a4cff','17474dff','ffd68aff','b76436ff')}
  assert len(sel) in (332 if not far else 155 if x==0 else 44 if x==5 else 46, 352 if not far else 112)
  uv=atlas(name,x,z,r)
  old.update(sel)
  eye.begin()
  eye.compass(eye.V(x,0,z),r,far)
  start=len(vs)
  for rec in eye.geom.verts:
   v=struct.unpack('<6f4s',rec)
   vs.append((*v,*uv(v)))
  area=0
  borders=Counter()
  for tri in eye.geom.tris:
   t=tuple(i+start for i in tri)
   ts.append(t)
   a,b,c=[vs[i]for i in t]
   if min(a[1],b[1],c[1])<0:continue
   cross=(b[0]-a[0])*(c[2]-a[2])-(b[2]-a[2])*(c[0]-a[0])
   assert cross>0 and a[4]>.999 and b[4]>.999 and c[4]>.999
   area+=cross*.5
   for u,v in [(a,b),(b,c),(c,a)]:borders[u[:3],v[:3]]+=1
  sides=16 if far else 48
  assert max(borders.values())==1
  assert sum(1 for a,b in borders if (b,a) not in borders)==sides
  assert abs(area-.5*sides*math.sin(2*math.pi/sides)*r*r)<.000005
  print(name,x,z,far,'area',round(area,5),'outer edges',sides)
 ts=[t for j,t in enumerate(ts) if j not in old]
 ids={k:i for i,k in enumerate(sorted({i for t in ts for i in t}))}
 raw=b''.join(struct.pack('<6f4s2f',*vs[i]) for i in ids)
 idx=b''.join(struct.pack('<3H',*(ids[k] for k in t))for t in ts)
 for key,val in [('m_IndexBuffer',idx.hex()),('_typelessdata',raw.hex()),('indexCount',len(ts)*3),('vertexCount',len(ids)),('m_VertexCount',len(ids)),('m_DataSize',len(raw))]:
  data,n=re.subn(key.encode()+rb': [0-9a-f]+',(key+': '+str(val)).encode(),data)
  assert n==1
 vv,tt=read(data)
 assert len(vv)==len(ids) and max(max(t) for t in tt)==len(vv)-1
 return data
if __name__=='__main__':
 sys.path.insert(0,'Tools/Lockwater/lockwater/lagoon')
 if '--apply' in sys.argv:
  process(lambda *args:rebuild(*args) and None)
  process(rebuild)
 else:process(inspect)
