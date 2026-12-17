"""Compare serialized far meshes to the verified pre-pass, including all unchanged subassets."""
from pathlib import Path
import re

out = Path("Tools/Tenth/Output")
folder = Path("Assets/Nightjar/Keelhouse/Quarters")

def rows(name):
    return [line.split("\t") for line in name.read_text().splitlines()]

models = {int(r[0]):r for r in rows(Path("Tools/Tenth/SpoolModels.tsv"))}
targets = {(Path(path), int(local)):(int(index),guid,name) for index,path,local,guid,name in rows(Path("Tools/Tenth/SpoolIDs.tsv"))}
assert len(targets)==len(models)==237
assert not set(models).intersection(int(r[1])for r in rows(Path("Tools/Tenth/DowelReview.tsv")))

def unpack(data):
    parts=re.split(rb"(?m)^--- !u!43 &(-?\d+)\r?\n",data)
    return {int(key):value for key,value in zip(parts[1::2],parts[2::2])}

def integer(mesh,name):
    return int(re.search(rb"(?m)^ +"+name+rb": (\d+)",mesh)[1])

def shape(mesh):
    return integer(mesh,b"indexCount")//3,integer(mesh,b"m_VertexCount")

def bounds(mesh):
    return re.search(rb"  m_LocalAABB:\r?\n    m_Center: [^\n]*\n    m_Extent: [^\n]*",mesh)[0]

seen=set()
summed=[0]*6
total=0
for file in sorted(folder.glob("Range *.asset")):
    before=(out/"DowelBackup"/file.name).read_bytes()
    after=file.read_bytes()
    a,b=unpack(before),unpack(after)
    assert list(a)==list(b)
    summed[4]+=len(before)
    summed[5]+=len(after)
    for key in a:
        total+=1
        old,new=shape(a[key]),shape(b[key])
        for i,v in enumerate((*old,*new)):
            summed[i]+=v
        if (file,key) not in targets:
            assert a[key]==b[key],(file,key)
            continue
        ix,guid,name=targets[file,key]
        record=models[ix]
        assert 'guid: '+guid in Path(str(file)+".meta").read_text()
        assert b"  m_Name: "+name.encode()+b"\n" in b[key]
        assert old==(int(record[3]),int(record[5])) and new==(int(record[4]),int(record[6]))
        assert 20<=new[0]<old[0] and 0<new[1]<=old[1]
        assert bounds(a[key])==bounds(b[key]),(file,key)
        seen.add(ix)
assert total==533 and seen==set(models)
print("Verified meshes",total,"changed",len(seen))
print("Triangles and vertices before, after, bytes before and after",summed)
