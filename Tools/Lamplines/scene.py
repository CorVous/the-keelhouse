"""Compare the reviewed scene, the local worktree and the source checkpoint."""
import sys,re,collections
from pathlib import Path
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/Lamplines/Output/Bound')
scene='Assets/Scenes/Keelhouse.unity'
base=split(git('show','559395ff:'+scene))
before=split((folder/'Base.unity').read_bytes())
data=Path(scene).read_bytes()
assert data==(folder/'Review.unity').read_bytes()==(folder/'End.unity').read_bytes()
after=split(data)
assert base.keys()==before.keys()==after.keys()
delta={k for k in before if before[k]!=after[k]}
sync={k for k in base if base[k]!=before[k]}
print('Changes',collections.Counter(k[0] for k in delta),'existing SDK flags',len(sync))
for k in sync:
    assert k[0]==114 and base[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==before[k]
def guid(name):
    return re.search(rb'guid: (\w+)',Path(name+'.meta').read_bytes())[1]
assert collections.Counter(k[0] for k in delta)=={104:1,157:1,220:1,108:17}
keep={(104,2),(157,3),(220,642470655)}
for k in delta:
    a,b=before[k],after[k]
    if k[0]==108:
        assert re.sub(rb'  m_BoundingSphereOverride: [^\n]+',b'',a)==re.sub(rb'  m_BoundingSphereOverride: [^\n]+',b'',b)
        assert b'm_UseBoundingSphereOverride: 0' in b
    elif k[0]==104:
        assert re.sub(rb'  m_IndirectSpecularColor: [^\n]+',b'',a)==re.sub(rb'  m_IndirectSpecularColor: [^\n]+',b'',b)
    elif k[0]==157:
        assert a.replace(guid('Assets/Scenes/Nightjar/LightingData.asset'),guid('Assets/Scenes/Keelhouse/LightingData.asset'))==b
    else:
        assert k in keep
        old=a.splitlines()
        new=b.splitlines()
        end=next((i for i,v in enumerate(old) if new[i]!=v),len(old))
        assert len(new)==len(old)+2373 and new[:end]+new[end+2373:]==old
        assert all(x.startswith(b'  - {x: ')for x in new[end:end+2373])
assert keep<=delta and not sync&delta
header=data[:data.index(b'--- !u!')]
assert header+b''.join(after.values())==data
def for_git():
    return header+b''.join(v if k in keep else base[k] for k,v in after.items())
