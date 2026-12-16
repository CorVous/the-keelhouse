"""Validate serialized edits independently of Unity's live scene."""
from pathlib import Path
import sys,collections,re
sys.path.insert(0,str(Path(__file__).resolve().parents[1]/'Range'))
from verify import split,git,project
scene='Assets/Scenes/Keelhouse.unity'
old=split(git('show','957a7463:'+scene))
new=split((project/scene).read_bytes())
changed=[k for k in old if old[k]!=new.get(k)]
added=new.keys()-old.keys()
print('changed',len(changed),changed[:10],'removed',len(old.keys()-new.keys()))
counts=collections.Counter(k[0] for k in added)
print('new',counts)
assert counts=={1:24,4:24,33:8,23:8,205:4,65:15}
assert len(changed)==1 and changed[0][0]==4
k=changed[0]
extra=[x for x in new[k].splitlines(keepends=True) if x not in old[k].splitlines(keepends=True)]
assert len(extra)==1 and new[k].replace(extra[0],b'')==old[k]
target=int(re.search(rb'fileID: (\d+)',extra[0])[1])
assert (4,target) in added
gid=int(re.search(rb'm_GameObject: \{fileID: (\d+)',new[4,target])[1])
assert b'm_Name: The runners tables' in new[1,gid]
