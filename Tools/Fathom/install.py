"""Install only the lower water mesh and a single non-colliding inlay renderer."""
import sys,re,csv
from pathlib import Path
sys.path.insert(0,'Tools')
from Range.verify import git,split
from water import verify
root=Path("Tools/Fathom")
trial=Path("Assets/Scenes/Keelhouse Trials.unity")
before=(root/"Output/Before.unity").read_bytes()
assert before==git("show","bafca33f:"+trial.as_posix())
src=split(before)
asset=Path("Assets/Nightjar/Keelhouse/Trials/Sounding pool.asset")
guid=re.search(rb'guid: (\w+)',Path(str(asset)+'.meta').read_bytes())[1]
def ref(i):return b'{fileID: '+str(i).encode()+b'}'
def assign(d,k,v):
 d,n=re.subn(rb'(?m)^  '+k+rb': .+$',b'  '+k+b': '+v,d)
 assert n==1
 return d
def fitted():
 verify('Make')
 refs={}
 for label,g,i in csv.reader((root/'Assets.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'):
  assert guid==g.encode()
  refs[label]=b'{fileID: '+i.encode()+b', guid: '+guid+b', type: 2}'
 assert set(refs)=={'Sounding pool','Chamber marks'}
 docs=src.copy()
 docs[33,12868184]=assign(src[33,12868184],b'm_Mesh',refs['Sounding pool'])
 orig=89171000000009000
 key=89171000000019000
 ids={i for t,i in docs}
 assert not ids.intersection(range(key,key+4))
 for n,t in enumerate((1,4,33,23)):
  d=docs[t,orig+n]
  for j in range(4):d=d.replace(str(orig+j).encode(),str(key+j).encode())
  if n==0:
   assert d.count(b'component:')==3
   d=assign(d,b'm_Name',b'Chamber marks')
  if n==1:assert b'm_Father: {fileID: 1125332417}'in d and b'm_LocalPosition: {x: 0, y: 0, z: 0}'in d
  if n==2:d=assign(d,b'm_Mesh',refs['Chamber marks'])
  if n==3:assert b'5f9a611da61b81447a04c49dcc71afc9' in d
  docs[t,key+n]=d
 parent=4,1125332417
 assert docs[parent].count(b'  m_Father:')==1
 docs[parent]=docs[parent].replace(b'  m_Father:',b'  - '+ref(key+1)+b'\n  m_Father:')
 assert set(k for k in src if docs[k]!=src[k])=={parent,(33,12868184)}
 # Keep SceneRoots last.
 order=[k for k in docs if k[0]!=1660057539]+[k for k in docs if k[0]==1660057539]
 built=before[:before.index(b'--- !u!')]+b''.join(docs[k]for k in order)
 assert split(built)==docs
 return built
if __name__=='__main__':
 out=fitted()
 if '--install' in sys.argv:
  assert trial.read_bytes()==before
  trial.write_bytes(out)
 assert trial.read_bytes()==out
 print('All original objects retained. Only the lower MeshFilter and child list changed. One renderer added.')
