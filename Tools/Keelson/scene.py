from pathlib import Path
import sys,re,collections
sys.path.insert(0,'Tools')
from Range.verify import git,split
folder=Path('Tools/Keelson/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
data=Path(scene).read_bytes()
after=split(data)
base=split(git('show','bc0691ed:'+scene))
assert base.keys()==before.keys()
syncs={k for k in base if base[k]!=before[k]}
assert all(k[0]==114 and base[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==before[k]for k in syncs)
delta={k for k in before if before[k]!=after.get(k)}
new=after.keys()-before.keys()
print('Editing flags',len(syncs),'changed',collections.Counter(k[0] for k in delta),'new',collections.Counter(k[0]for k in new))
path='Assets/Nightjar/Keelhouse/Evenfall/Keelson.asset'
guid=re.search(rb'guid: (\w+)',Path(path+'.meta').read_bytes())[1]
print('New mesh references',len(set(re.findall(rb'fileID: (-?\d+), guid: '+guid,data))))
assert not (before.keys()-after.keys())
assert collections.Counter(k[0]for k in delta)=={65:14,1:13,33:11,64:3}
assert len(new)==13 and all(t==64 for t,i in new)
assert len(set(re.findall(rb'fileID: (-?\d+), guid: '+guid,data)))==27
boxes=[int(line.split('\t')[-1]) for line in Path("Tools/Keelson/Inputs.tsv").read_text(encoding="utf-8-sig").splitlines()[14:]]
assert set(boxes)=={i for t,i in delta if t==65}
def owner(doc):
 return int(re.search(rb'm_GameObject: \{fileID: (\d+)\}',doc)[1])
assert {owner(before[65,i])for i in boxes[:-1]}=={owner(after[k])for k in new}
for k in new:
 doc=after[k]
 assert guid in doc and b'm_Enabled: 1' in doc and b'm_IsTrigger: 0'in doc
 assert b'  - component: {fileID: %d}'%k[1] in after[1,owner(doc)]
for t,i in delta:
 a,b=before[t,i],after[t,i]
 if t==65:assert a.replace(b'm_Enabled: 1',b'm_Enabled: 0')==b
 elif t==1:
  k=next(j for cls,j in new if owner(after[cls,j])==i)
  assert b.replace(b'  - component: {fileID: %d}\n'%k,b'')==a
 else:
  assert guid in b and re.sub(rb'  m_Mesh: .*',b'',a)==re.sub(rb'  m_Mesh: .*',b'',b)
assert all(before[k]==after[k] for k in syncs)
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(base[k] if k in syncs else v for k,v in after.items())
