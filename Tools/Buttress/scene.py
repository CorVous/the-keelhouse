from pathlib import Path
import sys,re,collections
sys.path.insert(0,'Tools')
from Range.verify import git,split
folder=Path('Tools/Buttress/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
data=Path(scene).read_bytes()
after=split(data)
base=split(git('show','25ce2c0e:'+scene))
assert base.keys()==before.keys()
syncs={k for k in base if base[k]!=before[k]}
assert all(k[0]==114 and base[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==before[k]for k in syncs)
delta={k for k in before if before[k]!=after.get(k)}
new=after.keys()-before.keys()
print('Editing flags',len(syncs),'changed',collections.Counter(k[0] for k in delta),'new',collections.Counter(k[0]for k in new))
path='Assets/Nightjar/Keelhouse/Evenfall/Buttress.asset'
guid=re.search(rb'guid: (\w+)',Path(path+'.meta').read_bytes())[1]
print('New mesh references',len(set(re.findall(rb'fileID: (-?\d+), guid: '+guid,data))))
assert not (before.keys()-after.keys())
assert collections.Counter(k[0]for k in delta)=={4:1}
assert collections.Counter(k[0]for k in new)=={1:36,4:36,33:36,23:36,64:18,205:18}
assert len(set(re.findall(rb'fileID: (-?\d+), guid: '+guid,data)))==36
p=next(iter(delta))
removed=after[p]
for k in new:
 doc=after[k]
 if k[0]in (64,33):assert guid in doc
 if k[0]==1:assert b'm_Name: Root profile' in doc or b'm_Name: Buttress - grove' in doc
 if k[0]==4 and b'm_Father: {fileID: %d}'%p[1] in doc:
  removed=removed.replace(b'  - {fileID: %d}\n'%k[1],b'')
assert removed==before[p]
assert all(before[k]==after[k]for k in syncs)
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(base[k] if k in syncs else v for k,v in after.items())
