"""Verify constraints on the source scene and account for all serialized changes."""
from pathlib import Path
from collections import Counter
import sys,re,subprocess
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent/'Range'))
from verify import split
project=here.parents[1]
scene='Assets/Scenes/Keelhouse.unity'
old=subprocess.check_output(['git','show','d6e1e912:'+scene],cwd=project)
before=split(old)
def plants(doc):
    return {k[1]:re.findall(rb'component: {fileID: (\d+)',v) for k,v in doc.items() if k[0]==1 and re.search(rb'm_Name: Wick \d (stem|silhouette)',v)}
def refs(doc):
    return set(map(int,re.findall(rb'{fileID: (-?\d+)}',doc)))
all_stems=plants(before)
assert len(all_stems)==7046
kind={k[1]:k[0] for k in before}
far=set()
stems=set()
for key,comp in all_stems.items():
    if b'silhouette' in before[1,key]:
        assert sorted(kind[int(i)] for i in comp)==[4,23,33]
        far.update([key,*map(int,comp)])
    else:
        assert sorted(kind[int(i)] for i in comp)==[4,23,33,205]
        stems.update([key,*map(int,comp)])
assert len(far)==3523*4 and len(stems)==3523*5
retire=far|{i for i in stems if kind[i]==205}
for (t,i),data in before.items():
    if i not in far and i not in stems:
        assert not refs(data)&retire, (t,i)
print('3,523 pairs. No outside references to the far plant objects or their old detail groups.')
if '--preflight' in sys.argv:
    assert (project/scene).read_bytes().replace(b'\r\n',b'\n')==old.replace(b'\r\n',b'\n')
    print('Source matches d6e1e912')
    sys.exit(0)

after=split((project/scene).read_bytes())
deleted=before.keys()-after.keys()
added=after.keys()-before.keys()
changed={k for k in before.keys() & after.keys() if before[k]!=after[k]}
def counts(keys):return Counter(t for t,i in keys)
print('Changes',counts(changed),'Retired',counts(deleted),'New',counts(added))
assert counts(deleted)==Counter({i:3163 for i in (1,4,23,33,205)})
assert all(i in retire for t,i in deleted)
assert counts(added)==Counter({i:442 for i in (1,4,23,33,205)})
assert not any(t not in (1,4) for t,i in changed)
newids={i for t,i in added}
gone={i for t,i in deleted}
def strip_fields(data):
    return re.sub(rb'(?m)^  (m_Children:.*(?:\n  - .*)*|m_Father:.*|m_RootOrder:.*)\n',b'',data)
for k in changed:
    t,i=k
    if t==1:
        assert i in stems
        def keep(match):
            return b'' if int(match[1]) in gone else match[0]
        assert re.sub(rb'(?m)^  - component: \{fileID: (\d+)\}\n',keep,before[k])==after[k]
    else:
        assert strip_fields(before[k])==strip_fields(after[k]),i
        if i not in stems:
            assert b'm_Name: The wick fields\n' in after[1,int(re.search(rb'm_GameObject: \{fileID: (\d+)',after[k])[1])]
for k in added|changed:
    assert not refs(after[k])&gone
    if k[0]==205:
        assert b'screenRelativeHeight: 0\n' in after[k]
assert all(before[t,i]==after[t,i] for t,i in before if i in stems and t in (23,33))
assert len(plants(after))==3523+360
print('All 3,523 original stem mesh bindings and renderers unchanged. All gameplay, collisions and non-plant assets unchanged in the scene.')
