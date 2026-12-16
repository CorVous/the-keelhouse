"""Run in the project root after the Brine install and Check passes."""
from pathlib import Path
import sys,collections,re,struct,csv
here=Path('Tools/Brine')
sys.path.insert(0,'Tools')
from Range.verify import git,split
scene='Assets/Scenes/Keelhouse.unity'
base='a5be4297'
old=split(git('show',base+':'+scene))
new=split(Path(scene).read_bytes())
delta=[k for k in old if new.get(k)!=old[k]]
fresh=new.keys()-old.keys()
print('Changed',collections.Counter(k[0]for k in delta),'Added',collections.Counter(k[0]for k in fresh))
assert collections.Counter(k[0]for k in delta)=={33:12,205:6,4:1}
assert collections.Counter(k[0]for k in fresh)=={1:36,33:36,4:36,23:36,205:18}
for k in delta:
    if k[0]==4:
        def remove(m):return b'' if (4,int(m[1]))in fresh else m[0]
        assert re.sub(rb'(?m)^  - \{fileID: (-?\d+)\}\r?\n',remove,new[k])==old[k]
    else:
        pattern=(rb'(?m)^  m_Mesh: .*' if k[0]==33 else rb'(?m)^  (m_LocalReferencePoint|m_Size|- screenRelativeHeight): .*')
        assert re.sub(pattern,b'',new[k])==re.sub(pattern,b'',old[k])
assert not git('diff','--name-only',base,'--','Assets/Scenes/Keelhouse Trials.unity')
project=Path('Assets/Nightjar/Keelhouse')
def guid(path):
    return re.search(rb'guid: (\w+)',Path(str(path)+'.meta').read_bytes())[1]
def faces(data):
    # Compare indexed triangles as multisets of 3 packed vertices. Include winding,
    # positions, float normals and the complete RGBA channel in the comparison.
    wide=int(re.search(rb' m_IndexFormat: (\d+)',data)[1])
    ix=bytes.fromhex(re.search(rb' m_IndexBuffer: (\w+)',data)[1].decode())
    v=bytes.fromhex(re.search(rb' _typelessdata: (\w+)',data)[1].decode())
    assert len(v)==28*int(re.search(rb' m_VertexCount: (\d+)',data)[1])
    for tri in struct.iter_unpack('<III' if wide else '<HHH',ix):
        face=b''.join(v[i*28:i*28+28] for i in tri)
        assert len(face)==84
        yield face
count=0
for bed in range(1,7):
    target=project/'Brine'/f'Sea fan {bed}.asset'
    blocks=split(target.read_bytes())
    assert len(blocks)==8
    for k in blocks:
        key=b'{fileID: '+str(k[1]).encode()+b', guid: '+guid(target)+b', type: 2}'
        assert sum(key in new[item] for item in list(fresh)+delta if item[0]==33)==1
    for title,suffix in [(f'Stairs Sea fan {bed} seed heads',b' folds'),(f'Rain far Sea fan {bed}',b' outline')]:
        src=project/'Waders'/(title+'.asset')
        if not src.exists():src=project/'Outer Works'/(title+'.asset')
        assert sum(guid(src) in old[k]for k in delta if k[0]==33)==1
        expected=collections.Counter(faces(src.read_bytes()))
        # Unity assigns the asset filename to the first near mesh on import.
        pieces=[]
        for (_,local_id),data in blocks.items():
            name=re.search(rb' m_Name: ([^\r\n]+)',data)[1]
            if local_id==4300000:
                assert name==target.stem.encode()
                name+=b' folds'
            if name.endswith(suffix):pieces.append(data)
        actual=collections.Counter(f for b in pieces for f in faces(b))
        assert len(pieces)==4 and actual==expected,title
        count+=sum(actual.values())
assert count==258076
print('All',count,'triangles retained byte for byte across both plant models. Original scripts, materials, colliders, paths and Trials unchanged.')
def rows(file):
    with (here/'Output'/(file+'.tsv')).open(encoding='utf-8-sig',newline='')as f:return list(csv.reader(f,delimiter='\t'))
saved=rows("Saved/Stats")
assert len(saved)==16 and saved==[r for r in rows("Selected/Stats")if r[1]=='High']
bounds=rows("Saved/Bounds")
assert len(bounds)==24 and min(float(a[-1]) for a in bounds)>42
before={r[0]:int(r[4]) for r in rows("Selected/Stats") if r[1]=='Before'}
assert all(int(r[4])<before[r[0]] for r in saved)
print("Selected fan triangles reduced",sum(before.values()),"to",sum(int(r[4]) for r in saved))
