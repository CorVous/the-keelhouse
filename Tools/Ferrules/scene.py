"""Compare the landing installation to its local scene snapshot."""
from pathlib import Path
import sys,collections,csv
sys.path.insert(0,'Tools')
from Range.verify import git,split
folder=Path('Tools/Ferrules/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
data=Path(scene).read_bytes()
after=split(data)
base=split(git('show','d785b48b:'+scene))
assert base.keys()==before.keys()
syncs={k for k in base if base[k]!=before[k]}
assert all(k[0]==114 and base[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==before[k]for k in syncs)
delta={k for k in before if before[k]!=after.get(k)}
new=after.keys()-before.keys()
counts=collections.Counter(k[0]for k in new)
print('Existing editor flags',len(syncs),'changed records',len(delta),list(delta)[:4],'new',counts)
import re
assert not new and before.keys()==after.keys()
print(collections.Counter(k[0]for k in delta))
path='Assets/Nightjar/Keelhouse/Evenfall/Ferrules.asset'
guid=re.search(rb'guid: (\w+)',Path(path+'.meta').read_bytes())[1]
for k in sorted(delta):
 assert guid in after[k]
 print(k,after[k].count(guid))
assert len(set(re.findall(rb'fileID: (-?\d+), guid: '+guid,data)))==29

assert collections.Counter(k[0]for k in delta)=={33:5,64:2,1001:1}
for k in delta:
 if k[0]==1001:
  pat=rb'    - target: \{fileID: (-?\d+), guid: 544e07614b3c20d4885247a1afbfbcdf,\n        type: 3\}\n      propertyPath: m_Mesh\n      value: \n      objectReference: \{fileID: (-?\d+), guid: (\w+),(?:\n        | )type: 2\}\n'
  assert re.sub(pat,b'',before[k])==re.sub(pat,b'',after[k])
  def refs(b):return {key:(file,src) for key,file,src in re.findall(pat,b)}
  a,b=refs(before[k]),refs(after[k])
  assert a.keys()<=b.keys()
  assert all(v[1]==guid for h,v in b.items()if a.get(h)!=v)
  assert sum(a.get(h)!=v for h,v in b.items())==22
 else:
  assert re.sub(rb'  m_Mesh: .*',b'',before[k])==re.sub(rb'  m_Mesh: .*',b'',after[k])
