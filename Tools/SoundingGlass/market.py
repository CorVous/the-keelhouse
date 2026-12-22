"""Keep the five fitted market mosaics intact when making the across-water view."""
from roses import *
def pack(d,vs,ts):
 ids={k:i for i,k in enumerate(sorted({i for t in ts for i in t}))}
 raw=b''.join(struct.pack('<6f4s2f',*vs[i]) for i in ids)
 idx=b''.join(struct.pack('<3H',*(ids[k] for k in t))for t in ts)
 for key,val in [('m_IndexBuffer',idx.hex()),('_typelessdata',raw.hex()),('indexCount',len(ts)*3),('vertexCount',len(ids)),('m_VertexCount',len(ids)),('m_DataSize',len(raw))]:
  d,n=re.subn(key.encode()+rb': [0-9a-f]+',(key+': '+str(val)).encode(),d)
  assert n==1
 return d
def tile(v):
 return abs(v[1])<.0001 and abs(v[2]-2)<=1.0001 and any(abs(v[0]-(27.85+5.7*j-44))<=1.0001 for j in range(5))
def faces(vs,ts):
 out=[]
 for t in ts:
  marks=[tile(vs[i])for i in t]
  assert all(marks) or not any(marks)
  if all(marks):out.append(t)
 return out
path=base/'Across'/'Distance 01.asset'
blob=path.read_bytes()
d=next(d for d in re.split(rb'(?=--- !u!43 )',blob) if b'm_Name: Across - Vela - shell walk and quays' in d)
vs,ts=read(d)
v,t=read((base/'Lockwater'/'Vela - shell walk and quays.asset').read_bytes())
old=set(faces(vs,ts));new=faces(v,t)
assert len(new)==2720 and len(old) in (730,2720)
if len(old)==730:
 tris=[t for t in ts if t not in old]+[tuple(i+len(vs)for i in tri)for tri in new]
 path.write_bytes(blob.replace(d,pack(d,vs+v,tris)))
path=base/'Lockwater'/'Yera - compass pier.asset'
d=path.read_bytes();vs,ts=read(d)
sel=[i for i,v in enumerate(vs) if v[6].hex()=='b76436ff' and abs(abs(v[0])-1.68)<.057 and abs(v[1]-.009)<1e-6 and min(abs(v[2]-k)for k in (3.395,8.985))<.0001]
assert len(sel) in (0,24)
for i in sel:vs[i]=(vs[i][0],.007,*vs[i][2:])
if sel:path.write_bytes(pack(d,vs,ts))
