"""Compare the six Along the nacre meshes in the local Windows scene to their measured Unity sources."""
from pathlib import Path
import csv,hashlib,re,struct,sys
T=Path(__file__).resolve().parent
O=T/'Output'
E=T/'Evidence/Camber'
def read(p):
 with p.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
def digest(b):return hashlib.sha256(b).hexdigest()
def source(path,expected,name,count):
 raw=path.read_bytes()
 assert digest(raw)==expected,path
 s,=[x for x in raw.decode('utf-8-sig').split('--- !u!43') if ('  m_Name: '+name+'\n') in x]
 assert 'm_IndexFormat: 0\n' in s
 idx=bytes.fromhex(re.search('m_IndexBuffer: (.*)',s)[1])
 data=bytes.fromhex(re.search('_typelessdata: (.*)',s)[1])
 channels=[tuple(map(int,x)) for x in re.findall(r'stream: (\d+)\s+offset: (\d+)\s+format: (\d+)\s+dimension: ([1-4])',s)]
 assert channels==[(0,0,0,3),(0,12,0,3),(0,24,2,4)]+([(0,28,0,4)] if len(channels)==4 else [])
 assert len(data)==count*(44 if len(channels)==4 else 28)
 return idx,data
def package(b,name,n,t,wide):
 def num(offset):return struct.unpack_from('<I',b,offset)[0]
 assert b[4:4+num(0)].decode()==name
 start=4+((num(0)+3)&-4)
 assert struct.unpack_from('<7I',b,start)==(1,0,t*3,0,0,0,n)
 ind=start+96
 assert num(ind)==t*6
 end=ind+4+t*6
 idx=b[ind+4:end]
 assert end%4==0 and num(end)==n and num(end+4)==14
 formats=list(struct.iter_unpack('<4B',b[end+8:end+64]))
 assert formats[:2]==[(0,0,0,3),(0,12,0,3)]
 assert [i for i,x in enumerate(formats) if x[3]]==([0,1,3,7] if wide else [0,1,3])
 if wide:
  assert formats[3]==(1,0,2,4) and formats[7]==(1,4,0,4)
  shift=(24*n+15)&-16
  assert num(end+64)==shift+20*n
  buf=memoryview(b)[end+68:end+68+num(end+64)]
  data=bytearray(n*44)
  for i in range(n):
   data[44*i:44*i+24]=buf[24*i:24*i+24]
   data[44*i+24:44*i+44]=buf[shift+20*i:shift+20*i+20]
  data=bytes(data)
 else:
  assert formats[3]==(0,24,2,4) and num(end+64)==28*n
  data=b[end+68:end+68+28*n]
 return idx,data
def check(rev,old):
 slot=O/('Local'+rev)
 rows=[]
 fit=read(E/'BendSaved/Fit.tsv')
 files=read(E/'Meshes.tsv')
 assert len(fit)==len(files)==6
 for i,(q,r) in enumerate(zip(fit,files)):
  assert q['id']==r['id']==str(i) and q['asset']==r['path']
  name=q['name']; n=int(q['vertices']); t=int(q['triangles'])
  prev=source(O/'BendBackup'/f'{i}.asset',r['previous_sha256'],name,n)
  now=source(T.parents[1]/r['path'],r['current_sha256'],name,n)
  assert prev[0]==now[0] and prev[1]!=now[1]
  idx,v=package((slot/f'Bend{i}.bin').read_bytes(),name,n,t,i!=5)
  expected=prev if old else now
  assert idx==expected[0],(name,'indices')
  assert v==expected[1],(name,'vertex difference',sum(a!=b for a,b in zip(v,expected[1])))
  stride=len(v)//n
  def changed(start,end):
   return sum(prev[1][k+start:k+end]!=now[1][k+start:k+end] for k in range(0,len(v),stride))
  positions=changed(0,12)
  assert positions>0 and changed(24,stride)==0
  rows.append([i,name,n,t,positions,changed(12,24),digest(idx),digest(v)])
 with (slot/'Walk.tsv').open('w',newline='',encoding='utf8') as f:
  w=csv.writer(f,delimiter='\t',lineterminator='\n')
  w.writerow('id name vertices triangles changedPositions changedNormals indexSHA256 vertexSHA256'.split())
  w.writerows(rows)
 print(rev,'six exact matches. Vertices, triangles, changed positions and normals:',*[sum(q[i] for q in rows) for i in range(2,6)])
if __name__=='__main__':
 if not __debug__:raise RuntimeError('Run with assertions')
 check('c4e6611e',True)
 if len(sys.argv)>1:check(sys.argv[1],False)
