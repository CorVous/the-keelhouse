from meshkit import *
from pathlib import Path
import re
home=Path(__file__).resolve().parent
assets=home.parents[2]/'Assets/Nightjar/Keelhouse'
def mesh(path,o):
 data=(assets/(path+'.asset')).read_bytes()
 raw=bytes.fromhex(re.search(rb'_typelessdata: (\w+)',data)[1].decode())
 stride=len(raw)//int(re.search(rb'm_VertexCount: (\d+)',data)[1])
 idx=bytes.fromhex(re.search(rb'm_IndexBuffer: (\w+)',data)[1].decode())
 fmt='<HHH' if b'm_IndexFormat: 0' in data else '<III'
 rows=[raw[i:i+stride]for i in range(0,len(raw),stride)]
 pts=[V(*struct.unpack_from('<3f',v))+o for v in rows]
 tri=list(struct.iter_unpack(fmt,idx))
 return rows,pts,tri
masts=[V(79+i*15,0,3+16*(i%3))for i in range(5)]
beds=[]
if __name__=='__main__':
 out=home/'proof';out.mkdir(exist_ok=True)
 models=[]
 for i,m in enumerate(masts):
  for path,o in [('Outer Works/Bloom Bed '+str(i+1),m-V(8,0,10)),('Spool/Cantor Voice '+str(i+1),m-V(6,-14,0))]:
   rows,pts,tri=mesh(path,o)
   name=path.split('/')[-1]
   print(name,len(rows[0]),[(round(min(k),2),round(max(k),2)) for k in zip(*pts)])
   if 'Bed' in name:
    for j,h in enumerate(masts):
     print(j+1,round(min(max(abs(v[0]-h[0]),abs(v[2]-h[2]))for v in pts if -.9<v[1]<2.5),3))
   raw=b''.join(r[:24]+(rgb('ddd1b6')if 'Bed' in name else r[24:27]+b'\xff') for r in rows)
   (out/(name+'.bin')).write_bytes(raw+b''.join(struct.pack('<3H',*t)for t in tri))
   models.append((name,'Body',*o,len(rows),len(tri)))
 (out/'Context.tsv').write_text(''.join('\t'.join(map(str,r))+'\n'for r in models))
