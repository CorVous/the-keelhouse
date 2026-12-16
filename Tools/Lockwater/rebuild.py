"""Rebuild Lockwater's local mesh buffers with Python 3.10 or newer. No Unity writes."""
from pathlib import Path
from hashlib import sha256
from subprocess import run
import csv,math,struct,sys
base=Path(__file__).resolve().parent
def read(path):
 with path.open(encoding="utf-8-sig") as f:return list(csv.reader(f,delimiter="\t"))
def save(out,name,rows):
 with (out/(name+'.tsv')).open('w',encoding='utf8',newline='')as f:
  csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
def check(name,b,n,m):
 assert 0<n<65536 and m>0 and 28*n+6*m==len(b),name
 for x,y,z,i,j,k,_ in struct.iter_unpack('<6fI',b[:n*28]):
  assert all(math.isfinite(t)for t in (x,y,z,i,j,k)) and abs(i*i+j*j+k*k-1)<.002,name
 for tri in struct.iter_unpack('<3H',b[n*28:]):
  assert len(set(tri))==3 and max(tri)<n,name
def build(out):
 dest=out/'Buffers'
 dest.mkdir(exist_ok=True)
 specs=[];hide=[];buffers={}
 for script in (out/'Sources.txt').read_text().splitlines():
  p=base/script
  run([sys.executable,'-B',str(p)],cwd=p.parent,check=True)
  hide+=read(p.with_name('Hide.tsv'))
  for r in read(p.with_name('Models.tsv')):
   name=r[0]
   b=p.with_name(name+'.bin').read_bytes()
   assert name not in buffers and sha256(b).hexdigest()==r[7],name
   check(name,b,int(r[5]),int(r[6]))
   buffers[name]=b
   specs.append(r)
 assert len({r[3]for r in hide})==len(hide)
 assert {r[0]for r in hide}<=buffers.keys()
 for name,b in buffers.items():(dest/(name+'.bin')).write_bytes(b)
 save(out,'Specs',specs);save(out,'Hide',hide)
 print(len(specs),'meshes',len(hide),'original renderers',sum(int(x[6])for x in specs),'triangles')

if __name__=='__main__':
 if '--lower' not in sys.argv:build(base)
 build(base/'Lower')
 for file,idcol in [('Hide.tsv',3),('Specs.tsv',0)]:
  assert not {r[idcol]for r in read(base/file)}.intersection(r[idcol]for r in read(base/'Lower'/file))

