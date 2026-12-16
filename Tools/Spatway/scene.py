from pathlib import Path
import sys,re,collections
sys.path.insert(0,'Tools')
from Range.verify import git,split
folder=Path('Tools/Spatway/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
data=Path(scene).read_bytes()
after=split(data)
base=split(git('show','03dcc31d:'+scene))
assert base.keys()==before.keys()
syncs={k for k in base if base[k]!=before[k]}
assert all(k[0]==114 and base[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==before[k]for k in syncs)
delta={k for k in before if before[k]!=after.get(k)}
new=after.keys()-before.keys()
print('Editing flags',len(syncs),'changed',collections.Counter(k[0] for k in delta),'new',collections.Counter(k[0]for k in new))
path='Assets/Nightjar/Keelhouse/Evenfall/Spatway.asset'
guid=re.search(rb'guid: (\w+)',Path(path+'.meta').read_bytes())[1]
print('New mesh references',len(set(re.findall(rb'fileID: (-?\d+), guid: '+guid,data))))
assert not (before.keys()-after.keys())
assert collections.Counter(k[0]for k in delta)=={33:18,64:9}
assert not new
assert len(set(re.findall(rb'fileID: (-?\d+), guid: '+guid,data)))==27
for k in delta:
 a,b=before[k],after[k]
 assert guid in b and re.sub(rb'  m_Mesh: .*',b'',a)==re.sub(rb'  m_Mesh: .*',b'',b)
assert all(before[k]==after[k]for k in syncs)
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(base[k] if k in syncs else v for k,v in after.items())
