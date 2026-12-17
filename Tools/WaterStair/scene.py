from pathlib import Path
import re,sys,hashlib
sys.path.insert(0,'Tools')
from Range.verify import split,git
D=Path('Tools/WaterStair/Output')
import collections
scene='Assets/Scenes/Keelhouse.unity'
base=split(git('show','3e5b7a51:'+scene))
before=split((D/'Before.unity').read_bytes())
data=Path(scene).read_bytes()
after=split(data)
assert base.keys()==before.keys() and before.keys()<=after.keys()
def same(k,a,b):
 if k[0]==108 and b'm_UseBoundingSphereOverride: 0' in b:
  return re.sub(rb'  m_BoundingSphereOverride: [^\n]+',b'',a)==re.sub(rb'  m_BoundingSphereOverride: [^\n]+',b'',b)
 return k[0]==114 and a.replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==b
dirty=[k for k in base if base[k]!=before[k]]
assert all(same(k,base[k],before[k])for k in dirty)

added=after.keys()-before.keys()
delta={k for k in before if before[k]!=after[k] and not same(k,before[k],after[k])}
print('existing',len(dirty),'new',collections.Counter(k[0]for k in added))

parent=(4,897684397)
mgr={(114,1045201979),(114,1045201980)}
print('changed existing',len(delta))
assert parent in delta and mgr<=delta
# The RED_SIM editor clears non-serialized shadow-bake camera references on the other point lights.
churn=delta-mgr-{parent}
def strip(a):
 return re.sub(rb'  serializedPublicVariablesBytesString: [^\n]+\n',b'',a).replace(b'  - {fileID: 2025913805}\n',b'')
for k in churn:
 assert k[0]==114 and b'guid: bd60f315ac85c994cabd7343747235d9' in after[k]and strip(before[k])==strip(after[k])
assert collections.Counter(k[0]for k in added)=={1:39,4:39,23:26,33:26,64:13,114:26,205:13}
asset=Path('Assets/Nightjar/Keelhouse/Evenfall/WaterStair.asset')
guid=re.search(rb'guid: (\w+)',Path(str(asset)+'.meta').read_bytes())[1]
assert all(guid in after[k] for k in added if k[0] in (33,64))
assert all(re.search(rb'  m_Name: (Return lantern - |Gauge profile|WaterStair - )',after[k])for k in added if k[0]==1)
assert all(b'  m_Enabled: 1' in after[k] for k in added if k[0]in(64,114,205,23))
orig=after[parent]
for k in added:
 if k[0]==4:orig=orig.replace(b'  - {fileID: %d}\n'%k[1],b'')
assert orig==before[parent]
for k in mgr:
 ids=set(int(v)for v in re.findall(rb'fileID: (\d+)',after[k]))
 assert sum((114,x)in added for x in ids)==13
 assert set(int(v)for v in re.findall(rb'fileID: (\d+)',before[k]))<=ids
assert (D/'SavedPoint.tsv').read_bytes()==(D/'SavePoint.tsv').read_bytes()
assert (D/'SavedTracks.tsv').read_bytes()==(D/'BeforeTracks.tsv').read_bytes()
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(v if k in added or k in mgr or k==parent else base[k]for k,v in after.items())
