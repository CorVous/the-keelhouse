from pathlib import Path
import re,sys,hashlib
sys.path.insert(0,'Tools')
from Range.verify import split,git
D=Path('Tools/Tenth/Output/Study')
import collections
scene='Assets/Scenes/Keelhouse.unity'
base=split(git('show','861674b8:'+scene))
before=split((D/'Before.unity').read_bytes())
data=Path(scene).read_bytes()
after=split(data)
assert base.keys()==before.keys() and before.keys()<=after.keys()
def same(k,a,b):
 if k[0]==108 and b'm_UseBoundingSphereOverride: 0' in b:
  return re.sub(rb'  m_BoundingSphereOverride: [^\n]+',b'',a)==re.sub(rb'  m_BoundingSphereOverride: [^\n]+',b'',b)
 if k[0]==114 and b'guid: bd60f315ac85c994cabd7343747235d9' in b:
  def strip(t):
   return re.sub(rb'  serializedPublicVariablesBytesString: [^\n]+\n',b'',t).replace(b'  - {fileID: 2025913805}\n',b'')
  if strip(a).replace(b"  _syncMethod: 0\n",b"  _syncMethod: 1\n")==strip(b):return True
 return k[0]==114 and a.replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==b

dirty=[k for k in base if base[k]!=before[k]]
print('prior changes',collections.Counter(k[0]for k in dirty))
added=after.keys()-before.keys()
delta={k for k in before if before[k]!=after[k] and not same(k,before[k],after[k])}
print('new',collections.Counter(k[0]for k in added),'changed',collections.Counter(k[0] for k in delta))


fog=(1001,1648505890)
def fog_unchanged(x):
 # Compare only with previously observed editor versions of this prefab.
 return b'      value: Volumetric Fog\n'in x and (x==base[fog] or hashlib.sha256(x).hexdigest()=='1e4fbe9c0009277e2b5d5ee89b21d9d798e161b53bd811cd802953de77318e1a')
sdk=(114,7111575897785925491)
assert hashlib.sha256((D/'Before.unity').read_bytes()).hexdigest()=='60c7e043540a48d2591c91fc79b9eb14de770fef2b365bd5d7e83758141929c3'

if fog in delta:
 assert fog_unchanged(after[fog])
 delta.remove(fog)
assert delta.isdisjoint(dirty)
def read(name):return [l.split('\t')for l in(D/(name+'.tsv')).read_text(encoding='utf8').splitlines()]
def levels(text):return [re.findall(rb'renderer: {fileID: (-?\d+)}',z)for z in text.split(b'  - screenRelativeHeight: ')[1:]]
def owner(t):return int(re.search(rb'm_GameObject: {fileID: (\d+)}',t)[1])

assert collections.Counter(k[0] for k in added)=={1:534,4:534,23:533,33:533,114:2}
root=(1660057539,9223372036854775807)
anchor=[k[1]for k in added if k[0]==4 and b'  m_Father: {fileID: 0}\n'in after[k]]
assert len(anchor)==1 and after[root]==before[root]+b'  - {fileID: %d}\n'%anchor[0]
assert delta=={root},list(delta)[:6]
assert before[root]==base[root]
ids=set()
assets=Path('Assets/Nightjar/Keelhouse/Quarters')
for p in assets.glob('Range *.asset'):
 guid=re.search(rb'^guid: (\w+)',Path(str(p)+'.meta').read_bytes(),re.M)[1]
 ids.update((i,guid) for i in re.findall(rb'^--- !u!43 &(-?\d+)',p.read_bytes(),re.M))
meshes=set()
for k in added:
 if k[0]==33:
  m=re.search(rb'm_Mesh: {fileID: (-?\d+), guid: (\w+), type: 2}',after[k])
  assert m
  meshes.add((m[1],m[2]))
 if k[0]==23:assert b'  m_Enabled: 0\n' in after[k]
assert len(ids)==533 and ids==meshes
detail=[int(r[0])for r in read('Details')]
assert len(set(detail))==len(detail)==13651
driver=next(after[k] for k in added if k[0]==114 and b'  details:' in after[k])
linked=[int(i)for i in re.findall(rb'  - {fileID: (-?\d+)}',driver.split(b'  details:')[1].split(b'  distant:')[0])]
assert len(linked)==len(detail)==len(set(linked))
for i,j in zip(detail,linked):
 assert base[23,j]==after[23,j]
 if i==j:assert b'  m_Enabled: 1\n'in after[23,j]
 else:assert b' stripped\n'in after[23,j] and b'm_CorrespondingSourceObject: {fileID: %d,'%i in after[23,j]
assert sum(i!=j for i,j in zip(detail,linked))==51

for k in added:
 if k[0]==114:
  refs=set(map(int,re.findall(rb'\{fileID: (\d+)\}',after[k])))
  assert set(linked)<=refs and {i for t,i in added if t==23}<=refs,(k,len(refs))
print('Verified independent root, 533 new meshes, 13651 original bindings and no changed colliders')
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(v if k in added or k in delta else base[k]for k,v in after.items())
