"""Guard the original scene, Unity save copies and local-only Udon sync flags."""
from pathlib import Path
import re,sys,collections
sys.path.insert(0,'Tools')
from Range.verify import git, split

folder=Path('Tools/SaltReach/Output')
scene='Assets/Scenes/Keelhouse.unity'
asset='Assets/Nightjar/Keelhouse/Outer Works/Splice - distant strands.asset'
initial=split((folder/'Initial.unity').read_bytes())
def changed(a,b):
    return {k for k in a if a[k]!=b.get(k)}
def flags(a,b):
    assert a.keys()==b.keys()
    differences=changed(a,b)
    print('Sync flags',len(differences))
    for k in differences:
        assert k[0]==114 and a[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==b[k],k
base=split(git('show','a41267ce:'+scene))
flags(base,initial)
before=split((folder/'Editor.unity').read_bytes())
flags(initial,before)
if '--check' in sys.argv:
    assert Path(scene).read_bytes()==(folder/'Initial.unity').read_bytes()
    sys.exit(0)
data=(folder/'Candidate.unity').read_bytes()
after=split(data)
delta=changed(before,after)
new=after.keys()-before.keys()
print('Changed',delta,'new',new)
assert delta=={(1,1041320738),(4,1041320739)}
assert collections.Counter(k[0] for k in new)=={1:1,4:1,23:1,33:1,205:1}
ids={kind:num for kind,num in new}
for k in delta:
    kind=205 if k[0]==1 else 4
    match=rb'(?m)^  - (?:component: )?\{fileID: '+str(ids[kind]).encode()+rb'\}\r?\n'
    assert re.sub(match,b'',after[k])==before[k].replace(b'm_Children: []',b'm_Children:')
guid=re.search(rb'guid: (\w+)',Path(asset+'.meta').read_bytes())[1]
assert guid in after[33,ids[33]]
assert b'm_Name: Splice - distant strands' in after[1,ids[1]]
assert b'3ca3da15ef40aa04c9bb4953f9205eb9' in after[23,ids[23]]
assert b'- screenRelativeHeight: 0\n' in after[205,ids[205]]
assert b'renderer: {fileID: 1041320740}' in after[205,ids[205]]
header=data[:data.index(b'--- !u!')]
assert header+b''.join(after.values())==data
if '--prepare' in sys.argv:
    assert Path(scene).read_bytes()==(folder/'Initial.unity').read_bytes()
    sys.exit(0)
assert Path(scene).read_bytes()==data
def for_git():
    return header+b''.join(base[k] if k in base and k not in delta else v for k,v in after.items())
