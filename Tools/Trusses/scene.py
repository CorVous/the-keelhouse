from pathlib import Path
import re,sys,hashlib
sys.path.insert(0,'Tools')
from Range.verify import split,git
D=Path('Tools/Trusses/Output')
import collections
scene='Assets/Scenes/Keelhouse.unity'
base=split(git('show','0777abe1:'+scene))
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
selected={l.split('\t')[0]for l in(D.parent/'Choices.tsv').read_text().splitlines()}
original=[r for r in tab('Input')if r[0].split('_')[0] in selected and not r[0].endswith('_-1')]
parent=(4,int(original[0][15]))
oldGroups={(205,int(r[2]))for r in original}
oldFilters={(33,int(r[4]))for r in original}
assert delta==oldGroups|oldFilters|{parent}
assert delta.isdisjoint(dirty)
assert collections.Counter(k[0]for k in added)=={1:72,4:72,23:72,33:72,205:24}
assert all(b'  m_Enabled: 1' in after[k]for k in added if k[0]in(205,23))
assert all(re.search(rb'  m_Name: (Truss span |Intermediate timber|Distant timber)',after[k])for k in added if k[0]==1)
for k in oldGroups:
 def strip(t):return re.sub(rb'  (m_LocalReferencePoint: |m_Size: |- screenRelativeHeight: )[^\n]+',b'',t)
 assert strip(before[k])==strip(after[k])
for k in oldFilters:
 assert before[k].split(b'm_Mesh:')[0]==after[k].split(b'm_Mesh:')[0]
def repl(m):return b'' if (4,int(m[1])) in added else m[0]
assert before[parent]==re.sub(rb'(?m)^  - \{fileID: (-?\d+)\}\n',repl,after[parent])
asset=Path('Assets/Nightjar/Keelhouse/Evenfall/Trusses.asset')
guid=re.search(rb'guid: (\w+)',Path(str(asset)+'.meta').read_bytes())[1]
assert all(guid in after[k]for k in oldFilters|added if k[0]==33)
assert len(tab('Saved/Mapped'))==105
assert (D/'Saved/Attributes.tsv').read_bytes()==(D/'Save/Attributes.tsv').read_bytes()
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(v if k in added or k in delta else base[k]for k,v in after.items())
