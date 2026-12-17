from pathlib import Path
import re,sys,hashlib
sys.path.insert(0,'Tools')
from Range.verify import split,git
D=Path('Tools/Seedbank/Output')
import collections
scene='Assets/Scenes/Keelhouse.unity'
base=split(git('show','0701a025:'+scene))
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
print('prior changes',collections.Counter(k[0]for k in dirty),'unexplained',[k for k in dirty if not same(k,base[k],before[k])][:4])
added=after.keys()-before.keys()
delta={k for k in before if before[k]!=after[k] and not same(k,before[k],after[k])}
print('new',collections.Counter(k[0]for k in added),'changed',collections.Counter(k[0] for k in delta))

assert all(same(k,base[k],before[k]) for k in dirty)
assert delta=={(1001,26097324)}
k=next(iter(delta))
pattern=rb'    - targetCorrespondingSourceObject: [^\n]+\n        type: 3}\n      insertIndex: -1\n      addedObject: {fileID: (\d+)}\n'
assert re.sub(pattern,b'',before[k])==re.sub(pattern,b'',after[k])
def sublists(q):
 return [collections.Counter(re.findall(pattern,p))for p in q.split(b'm_AddedComponents:')]
for typ,u,v in zip((4,205),sublists(before[k]),sublists(after[k])):
 assert not u-v
 assert v-u==collections.Counter(str(j).encode()for t,j in added if t==typ and b' stripped' not in after[t,j].split(b'\n')[0])
assert collections.Counter(k[0]for k in added)=={4:36,1:36,23:36,33:18,205:18}
fresh={k for k in added if b' stripped' not in after[k].split(b'\n',1)[0]}
assert collections.Counter(k[0]for k in fresh)=={1:18,4:18,23:18,33:18,205:18}
asset=Path('Assets/Nightjar/Keelhouse/Evenfall/Seedbank.asset')
guid=re.search(rb'guid: (\w+)',Path(str(asset)+'.meta').read_bytes())[1]
assert all(guid in after[k] for k in fresh if k[0]==33)
assert all(b'  m_Name: Seedbank - ' in after[k] for k in fresh if k[0]==1)
assert all(b'  m_Enabled: 1' in after[k] for k in fresh if k[0]in(205,23))
for suffix in ('Buffers','Silhouettes'):
 assert (D/('Saved'+suffix+'.tsv')).read_bytes()==(D/('Final'+suffix+'.tsv')).read_bytes()
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(v if k in added or k in delta else base[k]for k,v in after.items())
