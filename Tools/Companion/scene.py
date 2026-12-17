from pathlib import Path
import re,sys,hashlib
sys.path.insert(0,'Tools')
from Range.verify import split,git
D=Path('Tools/Companion/Output')
import collections
scene='Assets/Scenes/Keelhouse.unity'
base=split(git('show','3c1f2608:'+scene))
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
assert all((k==fog and fog_unchanged(before[k])) or same(k,base[k],before[k])for k in dirty)
if fog in delta:
 assert fog_unchanged(after[fog])
 delta.remove(fog)
def tab(k):return [l.split('\t') for l in (D/(k+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
filters={(33,i)for i in [680835535,1927683587,1713467099,837138169,172494407,2020100164,1380374939,444529178,2020340174,2020350163]}
cols={(64,i)for i in [680835533,837138167,1380374937,2020340172]}
posts={(4,1530518651),(4,2020320361)}
import base64,struct
lamp=(114,1530518649)
udon=(114,1530518650)
assert before[lamp].replace(b'Position: {x: 96, y: 7.58, z: -244}',b'Position: {x: 96, y: 8.92, z: -244}')==after[lamp]
payload=re.compile(rb'serializedPublicVariablesBytesString: ([^\n]+)')
def bytesof(data):return base64.b64decode(payload.search(data)[1])
assert payload.sub(b'',before[udon])==payload.sub(b'',after[udon])
def vec(y):return b' '.join(struct.pack('<f',c)for c in (96,y,-244))
original=bytesof(before[udon])
assert original.count(vec(7.58))==1
expected=bytearray(original.replace(vec(7.58),vec(8.92)))
# CopyProxyToUdon also serialized the component's computed scale and range flag.
for offset,name,was,now in [(6650,'SquaredScale',0,1),(18574,'IsRangeDirty',1,0)]:
 assert name.encode('utf-16le') in expected[offset-160:offset] and expected[offset]==was
 expected[offset]=now
assert bytes(expected)==bytesof(after[udon])
assert udon not in delta and same(udon,before[udon],after[udon])
# The editor stripped an unrelated camera reference before this work began.
# Keep the repository object table and all its original data except the position.
z=bytesof(base[udon])
assert z.count(vec(7.58))==1 and z.index(vec(7.58))==original.index(vec(7.58))
aligned=z.replace(vec(7.58),vec(8.92))
backing=base[udon].replace(payload.search(base[udon])[1],base64.b64encode(aligned))
assert bytesof(backing)==aligned and payload.sub(b'',backing)==payload.sub(b'',base[udon])
lights={lamp}
assert len(filters)==10 and not added and delta==filters|cols|posts|lights,delta^(filters|cols|posts|lights)
assert delta.isdisjoint(dirty)
asset=Path('Assets/Nightjar/Keelhouse/Evenfall/Companion.asset')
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
 return prefix+b''.join(backing if k==udon else v if k in added or k in delta else base[k]for k,v in after.items())
