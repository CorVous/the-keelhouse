from pathlib import Path
import re,sys,hashlib
sys.path.insert(0,'Tools')
from Range.verify import split,git
D=Path('Tools/Tenth/Output/Sight')
import collections
scene='Assets/Scenes/Keelhouse.unity'
base=split(git('show','790aae3f:'+scene))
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
assert hashlib.sha256((D/'Before.unity').read_bytes()).hexdigest()=='f11b5284997a971d9fe552ea6856de3c54f1a6a3e9f2b1073c0f047a56e0d9c1'

if fog in delta:
 assert fog_unchanged(after[fog])
 delta.remove(fog)
assert delta.isdisjoint(dirty)


log=(D.parent/'JoinedList.tsv').read_text(encoding='utf8').splitlines()
targets={(1,int(r.split('\t')[0]))for r in log}
assert not added and targets==delta and len(targets)==1370
go={k[1]:int(m[1])for k,x in before.items()if k[0] in (4,23,33) and(m:=re.search(rb'm_GameObject: {fileID: (\d+)}',x))}
refs={int(i)for k,x in before.items() if k[0]in (114,95,111)for i in re.findall(rb'\{fileID: (\d+)\}',x)}
deny=refs|{go[i]for i in refs if i in go}
assert not any(k in deny for _,k in targets)
for k in delta:
 assert before[k].replace(b'  m_StaticEditorFlags: 0\n',b'  m_StaticEditorFlags: 4\n')==after[k],k
print('Verified 1370 static batch flags with no direct behaviour or animation references')
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(v if k in added or k in delta else base[k]for k,v in after.items())
