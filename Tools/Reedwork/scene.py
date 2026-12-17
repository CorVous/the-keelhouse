from pathlib import Path
import sys,re,collections
sys.path.insert(0,'Tools')
from Range.verify import git,split
folder=Path('Tools/Reedwork/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
data=Path(scene).read_bytes()
after=split(data)
base=split(git('show','cc823cc6:'+scene))
assert base.keys()==before.keys()
syncs={k for k in base if base[k]!=before[k]}
def light_diff(k,a,b):
 return k[0]==108 and b'm_UseBoundingSphereOverride: 0' in b and re.sub(rb'  m_BoundingSphereOverride: [^\n]+',b'',a)==re.sub(rb'  m_BoundingSphereOverride: [^\n]+',b'',b)
assert all(light_diff(k,base[k],before[k]) or k[0]==114 and base[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==before[k]for k in syncs)
delta={k for k in before if before[k]!=after.get(k)}
new=after.keys()-before.keys()
print('Editing flags',len(syncs),'changed',collections.Counter(k[0] for k in delta),'new',collections.Counter(k[0]for k in new))
path='Assets/Nightjar/Keelhouse/Evenfall/Reedwork.asset'
guid=re.search(rb'guid: (\w+)',Path(path+'.meta').read_bytes())[1]
print('New mesh references',len(set(re.findall(rb'fileID: (-?\d+), guid: '+guid,data))))
assert not (before.keys()-after.keys())
drift={k for k in delta if light_diff(k,before[k],after[k])}
delta-=drift
assert collections.Counter(k[0]for k in delta)=={4:1}
assert collections.Counter(k[0]for k in new)=={1:84,4:84,33:84,23:84,64:42,205:42}
assert len(set(re.findall(rb'fileID: (-?\d+), guid: '+guid,data)))==84
p=next(iter(delta))
removed=after[p]
for k in new:
 doc=after[k]
 if k[0]in (64,33):assert guid in doc
 if k[0]==1:assert b'm_Name: Pier profile' in doc or b'm_Name: Reedwork - bent' in doc
 if k[0]==4 and b'm_Father: {fileID: %d}'%p[1] in doc:
  removed=removed.replace(b'  - {fileID: %d}\n'%k[1],b'')
assert removed==before[p]
assert all(before[k]==after[k]for k in syncs-drift)
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(base[k] if k in syncs|drift else v for k,v in after.items())
