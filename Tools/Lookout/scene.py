from pathlib import Path
import re,sys,hashlib
sys.path.insert(0,'Tools')
from Range.verify import split,git
D=Path('Tools/Lookout/Output')
import collections
scene='Assets/Scenes/Keelhouse.unity'
base=split(git('show','4c2bc2b2:'+scene))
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

# Unity normalized the new UdonSharp lanterns on the editor's next update.
# Their mirrored settings are the only pending edits in the reviewed copy.
copy=split((D/'Editor.unity').read_bytes())
previous={k for k in copy if copy[k]!=before[k]}
assert previous=={(114,i) for i in (808577834,808577836,1063429971,1063429972,1634300660,1634300661)}
for k in previous:
 assert after[k]==copy[k]
 if b'RuntimeShadowResolution:' in copy[k]:
  assert before[k].replace(b'RuntimeShadowResolution: 128',b'RuntimeShadowResolution: 256').replace(b'ShadowMapUsesCubemap: 1',b'ShadowMapUsesCubemap: 0')==copy[k]
 else:
  def trim(q):return re.sub(rb'  serializedPublicVariablesBytesString: [^\n]+\n',b'',q)
  assert trim(before[k]).replace(b'm_ObjectHideFlags: 0',b'm_ObjectHideFlags: 2')==trim(copy[k])
assert collections.Counter(k[0]for k in added)=={1:6,4:6,23:6,33:6,205:6}
actual=set()
for r in tab('Plan'):
 mesh=before[33,int(tab('Stock')[int(r[0])][2])]
 k=(1,int(re.search(rb'm_GameObject: {fileID: (\d+)}',mesh)[1]))
 u=(4,int(re.search(rb'component: {fileID: (\d+)}',before[k])[1]))
 actual.update([k,u])
 assert before[k]==re.sub(rb'  - component: {fileID: (\d+)}\n',lambda m:b'' if (205,int(m[1]))in added else m[0],after[k])
 assert before[u]==re.sub(rb'  m_Children:\n  - {fileID: (\d+)}\n',lambda m:b'  m_Children: []\n' if (4,int(m[1])) in added else m[0],after[u])
assert delta==previous|actual,delta-previous-actual
assert not dirty&delta if isinstance(dirty,set)else not set(dirty)&delta
asset=Path('Assets/Nightjar/Keelhouse/Evenfall/Lookout.asset')
guid=re.search(rb'guid: (\w+)',Path(str(asset)+'.meta').read_bytes())[1]
assert all(guid in after[k]for k in added if k[0]==33)
assert all(b'  m_Name: Lookout - ' in after[k]for k in added if k[0]==1)
assert all(b'  m_Enabled: 1' in after[k]for k in added if k[0]in(205,23))
assert tab('FineBuffers')==tab('SavedBuffers')
assert len(tab('SavedEdges'))==24 and not any(int(r[4])>2 for r in tab('SavedEdges'))
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(v if k in added or k in delta else base[k]for k,v in after.items())
