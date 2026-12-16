"""Audit all changes to the serialized world, including collisions and object references."""
from pathlib import Path
from collections import Counter
import re,subprocess,sys
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent/'Range'))
from verify import split
project=here.parents[1]
scene='Assets/Scenes/Keelhouse.unity'
raw=subprocess.check_output(['git','show','19038ffe:'+scene],cwd=project).replace(b'\r\n',b'\n')
before=split(raw)
def num(data,label):
    return int(re.search(label+rb': \{fileID: (-?\d+)',data)[1])
def owner(doc):return num(doc,b'm_GameObject')
def ids(doc):return set(map(int,re.findall(rb'{fileID: (-?\d+)}',doc)))
def components(go):
    return list(map(int,re.findall(rb'component: {fileID: (\d+)',before[1,go])))
cls={i:t for t,i in before}
keep=set()
drop=set()
upper=set()
removedmeshes=set()
layout=(here/'Accepted.tsv').read_text(encoding='utf-8-sig').splitlines()
for line in layout:
    for renderer in map(int,line.split('\t')[-1].split(',')):
        child=owner(before[23,renderer])
        tr,= [i for i in components(child) if cls[i]==4]
        parent=num(before[4,tr],b'm_Father')
        go=owner(before[4,parent])
        lod,=[i for i in components(go)if cls[i]==205]
        filt,=[i for i in components(child)if cls[i]==33]
        assert renderer in ids(before[205,lod])
        assert sorted(cls[i] for i in components(child))==[4,23,33]
        drop.update([child,*components(child),lod])
        keep.update([parent,go])
        removedmeshes.add(re.search(rb'm_Mesh: ([^\n]+)',before[33,filt])[1])
assert len(drop)==290*5 and len(keep)==580
for (t,i),v in before.items():
    if i not in drop and i not in keep:assert not ids(v)&drop,(t,i)
print('No scene references from outside the selected groups to the retired objects.')
if '--preflight' in sys.argv:
    assert (project/scene).read_bytes().replace(b'\r\n',b'\n')==raw
    print('Scene matches 19038ffe')
    sys.exit(0)
new=(project/scene).read_bytes().replace(b'\r\n',b'\n')
after=split(new)
deleted=before.keys()-after.keys()
added=after.keys()-before.keys()
changed={k for k in before.keys() & after.keys() if before[k]!=after[k]}
print('Changed',Counter(t for t,i in changed),'Added',Counter(t for t,i in added))
assert deleted=={(cls[i],i)for i in drop}
assert Counter(t for t,i in added)==Counter({t:85 for t in (1,4,23,33,205)})
def strip(v):
    v=v.replace(b'm_LocalRotation: {x: -0, y: -0, z: -0, w: 1}',b'm_LocalRotation: {x: 0, y: 0, z: 0, w: 1}')
    return re.sub(rb'(?m)^  (m_Children:.*(?:\n  - .*)*|m_Father:.*|m_RootOrder:.*)\n',b'',v)
for k in changed:
    t,i=k
    if t==1:
        assert i in keep
        assert re.sub(rb'(?m)^  - component: \{fileID: (\d+)\}\n',
            lambda m:b'' if int(m[1])in drop else m[0],before[k])==after[k]
    else:
        assert t==4 and strip(before[k])==strip(after[k]),k
        assert i in keep or b'm_Name: The Exchange and the long court\n' in before[1,owner(before[k])]
for k in added|changed:
    assert not ids(after[k])&drop
    if k[0]==205:assert b'screenRelativeHeight: 0\n' in after[k]
retained={re.search(rb'm_Mesh: ([^\n]+)',data)[1]for (t,i),data in after.items()if t==33 and b'm_Mesh: ' in data}
print('Original distant mesh references retained elsewhere in filters',len(removedmeshes&retained))
print('All original colliders, close and intermediate mesh bindings, material settings and gameplay data retained.')
