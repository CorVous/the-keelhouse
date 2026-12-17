from pathlib import Path
import re,sys,hashlib
sys.path.insert(0,'Tools')
from Range.verify import split,git
D=Path('Tools/Tenth/Output')
import collections
scene='Assets/Scenes/Keelhouse.unity'
base=split(git('show','9da0aee4:'+scene))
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
assert hashlib.sha256((D/'Before.unity').read_bytes()).hexdigest()=='0e2ae845910a40505c891cfd2da2cdbd1d9b05230496b04065e7cd19d6116543'
assert all((k==sdk and hashlib.sha256(before[k]).hexdigest()=='2abae7bf2febc5cb07e6ad15cfa422c1885a187b6125e62da8a9b1ab7df3dccd') or (k==fog and fog_unchanged(before[k])) or same(k,base[k],before[k])for k in dirty)
if fog in delta:
 assert fog_unchanged(after[fog])
 delta.remove(fog)

assert not added and delta.isdisjoint(dirty)


def read(name):return [r.split('\t') for r in (D/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
manifest=read('Manifest')
def kind(label):
 return 205 if label in ('Joined','Lead') else 23 if label in ('Packed','Covered') else 33
target={(kind(label),int(k)):label for k,label,_ in manifest}
print(collections.Counter(s.split()[0]for s in target.values()))
assert len(target)==len(manifest) and set(target)==delta,(len(target),len(delta),list(set(target)^delta)[:5])
assets=Path('Assets/Nightjar/Keelhouse/Tenth')
ids={re.search(rb'^guid: (\w+)',f.read_bytes(),re.M)[1]for f in assets.glob('*.asset.meta')}
meshes=set()
for k,op in target.items():
 left=before[k];right=after[k]
 if k[0]==23:
  assert left.replace(b'  m_Enabled: 1\n',b'  m_Enabled: 0\n')==right,k
 if k[0]==33:
  assert left.split(b'  m_Mesh:')[0]==right.split(b'  m_Mesh:')[0],k
  m=re.search(rb'm_Mesh: {fileID: (-?\d+), guid: (\w+), type: 2}',right)
  assert m and m[2] in ids and (m[1],m[2])not in meshes,k
  meshes.add((m[1],m[2]))
 if k[0]==205:
  assert left.split(b'  m_LocalReferencePoint:')[0]==right.split(b'  m_LocalReferencePoint:')[0]
  if op=='Joined':
   assert b'  m_LODs: []' in right and b'  m_Enabled: 0' in right,k
  if op=='Lead':
   assert b'  m_Enabled: 1' in right and b'  - screenRelativeHeight: 0\n' in right,k
def levels(text):
 return [re.findall(rb'renderer: {fileID: (-?\d+)}',z)for z in text.split(b'  - screenRelativeHeight: ')[1:]]
def get(g):return (205,int(g))
for r in read('Compact'):
 gs=[get(k) for k in r[5].split(',')]
 if gs[0] not in target:continue
 orig=[levels(before[k])for k in gs];new=levels(after[gs[0]])
 assert len(new)==len(orig[0]) and new[-1]==orig[0][-1]
 for i in range(len(new)-1):assert new[i]==sum((src[i]for src in orig),[])
 for src in orig[1:]:assert target[23,int(src[-1][0])]=='Covered'
print('Mesh references',len(meshes),'asset groups',len(ids))
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(v if k in added or k in delta else base[k]for k,v in after.items())
