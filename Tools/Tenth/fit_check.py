from pathlib import Path
import re,subprocess
base=Path('Tools/Tenth')
out=base/'Output'
def table(name):
 return [x.split('\t')for x in (out/name).read_text().splitlines()]
targets={r[0]:r for r in table('ReachFitMeshes.tsv')}
ids={(p,int(i)):(g,guid,n)for g,p,i,guid,n in table('ReachIDs.tsv')}
assert len(ids)==len(targets)==681
def contents(data):
 chunks=re.split(rb'^--- !u!43 &(-?\d+)\r?\n',data,flags=re.M)
 return dict(zip(map(int,chunks[1::2]),chunks[2::2]))
def number(s,k):return int(re.search(rb'^ +'+k+rb': (\d+)',s,re.M)[1])
def metric(s):return number(s,b'indexCount')//3,number(s,b'm_VertexCount')
seen=set()
sizes=[0,0]
triangles=[0,0]
total=0
for path in sorted(Path('Assets/Nightjar/Keelhouse/Longview').glob('Reach *.asset')):
 raw=subprocess.check_output(['git','show','8bddeebf:'+path.as_posix()])
 if raw.startswith(b'version https://git-lfs'):
  from hashlib import sha256
  digest=raw.split(b'sha256:')[1].split()[0].decode()
  f=out/'ReachBackup'/path.name
  if not f.exists():
   f=Path(subprocess.check_output(['git','rev-parse','--git-dir']).decode().strip())/'lfs'/'objects'/digest[:2]/digest[2:4]/digest
  raw=f.read_bytes()
  assert sha256(raw).hexdigest()==digest
 cur=path.read_bytes()
 sizes[0]+=len(raw);sizes[1]+=len(cur)
 a=contents(raw);b=contents(cur)
 assert a.keys()==b.keys()
 total+=len(a)
 for i in a:
  key=path.as_posix(),i
  left,right=metric(a[i]),metric(b[i])
  triangles[0]+=left[0];triangles[1]+=right[0]
  if key not in ids:
   assert a[i]==b[i],key
   continue
  g,guid,name=ids[key]
  assert 'guid: '+guid in Path(str(path)+'.meta').read_text()
  assert b'  m_Name: '+name.encode()+b'\n' in b[i],key
  row=targets[g]
  assert left==(int(row[1]),int(row[3])) and right==(int(row[2]),int(row[4])),key
  assert right[0]>=16 and left[0]>right[0] and right[1]>0
  seen.add(g)
assert total==1077 and seen==targets.keys()
print('Models',total,'changed',len(seen),'triangles',triangles,'asset bytes',sizes)
