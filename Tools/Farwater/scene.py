from pathlib import Path
import re,sys,hashlib
sys.path.insert(0,'Tools')
from Range.verify import split,git
D=Path('Tools/Farwater/Output')
import collections
scene='Assets/Scenes/Keelhouse.unity'
base=split(git('show','bed0acc1:'+scene))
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
assert hashlib.sha256((D/'Before.unity').read_bytes()).hexdigest()=='4eb76419a565e0501e32cb2a5da5fea10d638ff10c7637bebe79ab28b53e15b8'
assert all((k==sdk and hashlib.sha256(before[k]).hexdigest()=='2abae7bf2febc5cb07e6ad15cfa422c1885a187b6125e62da8a9b1ab7df3dccd') or (k==fog and fog_unchanged(before[k])) or same(k,base[k],before[k])for k in dirty)
if fog in delta:
 assert fog_unchanged(after[fog])
 delta.remove(fog)

assert not added and delta.isdisjoint(dirty)
plan=collections.defaultdict(dict)
for l in (D.parent/'Selected.tsv').read_text().splitlines():
 k,j,old,new,*rest=l.split('\t')
 plan[(205,int(k))][int(j)]=(float(old),float(new))
assert set(plan)==delta,(len(plan),len(delta),list(set(plan)^delta)[:6])
field=rb'  - screenRelativeHeight: ([^\n]+)'
for k in delta:
 assert re.sub(field,b'',before[k])==re.sub(field,b'',after[k]),k
 x,y=([float(v)for v in re.findall(field,d[k])]for d in (before,after))
 assert len(x)==len(y) and x[-1]==y[-1]==0 and all(a>b for a,b in zip(y,y[1:]))
 assert {i for i in range(len(x))if x[i]!=y[i]}==set(plan[k])
 for j,(a,b)in plan[k].items():
  assert abs(x[j]-a)<1e-6 and abs(y[j]-b)<1e-6 and x[j]<y[j]<1
mat='Assets/Nightjar/Keelhouse/Bloom/Pale bank.mat'
m=(D/'Before.mat').read_bytes()
assert git('show','bed0acc1:'+mat)==m
# On save Unity serialized two previously implicit shader defaults.
shader=Path('Assets/Nightjar/Bloom.shader').read_text()
assert 'Float)=-3' in shader and 'Vector)=(63,58,432,230)' in shader
assert Path(mat).read_bytes().replace(b'    - _SunBase: -3\n    m_Colors:\n    - _SunBounds: {r: 63, g: 58, b: 432, a: 230}',b'    m_Colors: []')==m.replace(b'm_EnableInstancingVariants: 0',b'm_EnableInstancingVariants: 1')
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(v if k in added or k in delta else base[k]for k,v in after.items())
