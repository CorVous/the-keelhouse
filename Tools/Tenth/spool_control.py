"""Restore only the original mesh data to a local test stream for the same-frame control."""
from spool_check import out, targets, folder, unpack, integer, shape
import struct
import re

with (out/"SpoolControl.bin").open("wb") as f:
    for file in sorted(folder.glob("Range *.asset")):
        for key, value in unpack((out/"DowelBackup"/file.name).read_bytes()).items():
            if (file,key) not in targets:
                continue
            idx,_,_ = targets[file,key]
            triangles,vertices = shape(value)
            data = bytes.fromhex(re.search(rb"    _typelessdata: ([0-9a-f]+)",value)[1].decode())
            ids = bytes.fromhex(re.search(rb"  m_IndexBuffer: ([0-9a-f]+)",value)[1].decode())
            width = 4 if integer(value,b"m_IndexFormat") else 2
            assert len(ids)==triangles*3*width and len(data)==integer(value,b"m_DataSize")
            f.write(struct.pack("<iiiii",idx,vertices,len(data),triangles*3,width))
            f.write(data)
            f.write(ids)
