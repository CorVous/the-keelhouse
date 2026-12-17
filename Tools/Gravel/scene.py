from pathlib import Path
import re,sys,hashlib
sys.path.insert(0,'Tools')
from Range.verify import split,git
D=Path('Tools/Gravel/Output')
import collections
scene='Assets/Scenes/Keelhouse.unity'
base=split(git('show','01339ef7:'+scene))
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
assert hashlib.sha256((D/'Before.unity').read_bytes()).hexdigest()=='6d600e60b8e277934bd2388e58cff991b5e68e9afb405b5933a3d7bf6ca3276f'
assert all((k==sdk and hashlib.sha256(before[k]).hexdigest()=='ec2067e1dd4cbeac9a715cbc2d2368d4f636248bbc3223047d35cf082e02f097') or (k==fog and fog_unchanged(before[k])) or same(k,base[k],before[k])for k in dirty)
if fog in delta:
 assert fog_unchanged(after[fog])
 delta.remove(fog)
def tab(k):return [l.split('\t') for l in (D/(k+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
filters={(33,int(r[0])) for r in tab('SavedAnchors') if r[0].isdigit()}
cols={(64,i)for i in [1113768110]}
posts={(4,2020320191),(4,2020320181),(4,2020320201)}
assert len(filters)==2 and not added and delta==filters|cols|posts,delta^(filters|cols|posts)
assert delta.isdisjoint(dirty)
asset=Path('Assets/Nightjar/Keelhouse/Evenfall/Gravel.asset')
guid=re.search(rb'guid: (\w+)',Path(str(asset)+'.meta').read_bytes())[1]
for k in posts:
 assert re.sub(rb'  m_LocalPosition: [^\n]+',b'',after[k])==re.sub(rb'  m_LocalPosition: [^\n]+',b'',before[k])
for k in filters|cols:
 assert guid in after[k] and re.sub(rb'  m_Mesh: [^\n]+',b'',after[k])==re.sub(rb'  m_Mesh: [^\n]+',b'',before[k])
for group in ['Walk','Anchors']:
 assert (D/('Saved'+group+'.tsv')).read_bytes()==(D/('Save'+group+'.tsv')).read_bytes()
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(v if k in added or k in delta else base[k]for k,v in after.items())
