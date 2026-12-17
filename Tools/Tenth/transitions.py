from pathlib import Path
import re,sys,hashlib
sys.path.insert(0,'Tools')
from Range.verify import split,git
D=Path('Tools/Tenth/Output/TideCost')
import collections
scene='Assets/Scenes/Keelhouse.unity'
base=split(git('show','0b262921:'+scene))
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
assert hashlib.sha256((D/'Before.unity').read_bytes()).hexdigest()=='1cb8d4b6d936ae9ef4f058fa8801946c66079f39345255425df6ef0b779c15ae'

if fog in delta:
 assert fog_unchanged(after[fog])
 delta.remove(fog)
assert delta.isdisjoint(dirty)

log=(D/'CutGroups.tsv').read_text(encoding='utf8').splitlines()
targets={(205,int(r.split('\t')[0]))for r in log}
assert not added and targets==delta and len(targets)==2484
pat=rb'  - screenRelativeHeight: ([^\n]+)\n'
for k in delta:
 assert re.sub(pat,b'',before[k])==re.sub(pat,b'',after[k])
 a=list(map(float,re.findall(pat,before[k])))
 b=list(map(float,re.findall(pat,after[k])))
 assert len(a)==len(b)and a[-1]==b[-1]==0
 assert all(u<=v<=1 for u,v in zip(a,b))and all(u>v for u,v in zip(b,b[1:]))
print('Verified 2484 transition edits only')
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(v if k in added or k in delta else base[k]for k,v in after.items())
