"""Build the editor-only distant index table from the Unity survey and forms.cjs output.
Keys include the exact source positions and topology. No asset paths or Unity IDs.
"""
from pathlib import Path
import struct, hashlib, gzip
from array import array
import sys
assert sys.byteorder == "little"
base=Path(__file__).parent
source=base/"Output"
def rows(name):
    return [r.split("\t") for r in (source/name).read_text(encoding="utf-8-sig").splitlines()]
forms={int(r[0]):r for r in rows("Forms.tsv")}
plans={}
with (source/"Coarse.bin").open("rb") as f:
    while header:=f.read(16):
        i,n,tris,m=struct.unpack("<IIII",header)
        kind=forms[i][1]
        indices=array('I')
        indices.fromfile(f,m)
        if not (kind=="proxy" or kind in ("mid","last") and float(forms[i][8])>=50):
            continue
        assert max(indices)<n and len(indices)%3==0
        plans[i]=indices
table={}
with (source/"Forms.bin").open("rb") as f:
    while header:=f.read(12):
        i,v,count=struct.unpack("<III",header)
        if i not in plans:
            f.seek(12*v+4*count,1)
            continue
        old=f.read(12*v+4*count)
        key=hashlib.sha256(old).digest()
        packed=array('H' if v<=65535 else 'I',plans[i]).tobytes()
        record=struct.pack("<III",v,count,len(plans[i]))+key+packed
        # Repeated forms can have different entry distances. Keep the denser copy.
        if key not in table or len(record)>len(table[key]):
            table[key]=record
target=base/"Distant.indices.gz"
with target.open("wb") as stream,gzip.GzipFile(mode='wb',fileobj=stream,mtime=0,compresslevel=6) as f:
    f.write(b"NJD1"+struct.pack("<I",len(table)))
    for key in sorted(table):
        f.write(table[key])
print("Selected",len(plans),"renderer meshes,",len(table),"distinct,",target.stat().st_size,"bytes")

