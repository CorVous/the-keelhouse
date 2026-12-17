from pathlib import Path
import re,sys,hashlib
sys.path.insert(0,'Tools')
from Range.verify import split,git
D=Path('Tools/Stillwater/Output')
import collections
scene='Assets/Scenes/Keelhouse.unity'
base=split(git('show','9ce5c07b:'+scene))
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
assert hashlib.sha256((D/'Before.unity').read_bytes()).hexdigest()=='b0c749b0a00f35bd9ee3644763ad4d624e033d0553116343a574682d94ba31e6'
assert all((k==sdk and hashlib.sha256(before[k]).hexdigest()=='2abae7bf2febc5cb07e6ad15cfa422c1885a187b6125e62da8a9b1ab7df3dccd') or (k==fog and fog_unchanged(before[k])) or same(k,base[k],before[k])for k in dirty)
if fog in delta:
 assert fog_unchanged(after[fog])
 delta.remove(fog)

assert not added and delta.isdisjoint(dirty)

ids={(23,int(row.split('\t')[0])) for row in (D/'Chosen.tsv').read_text().splitlines()}
assert len(ids)==9795 and ids==delta,(len(ids),len(delta),list(ids^delta)[:6])
for k in ids:
 expected=before[k]
 for tag in (b'm_LightProbeUsage',b'm_ReflectionProbeUsage'):
  assert expected.count(tag+b': 1\n')==1
  expected=expected.replace(tag+b': 1\n',tag+b': 0\n')
 assert after[k]==expected,k
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(v if k in added or k in delta else base[k]for k,v in after.items())
