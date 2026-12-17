from pathlib import Path
import subprocess,re
from hashlib import sha256
source=Path("Assets/Nightjar/Keelhouse/Lockwater")
out=Path("Tools/Tenth/Output/StaveBackup")
out.mkdir(exist_ok=True)
files=sorted(source.glob("Yera - *.asset"))
assert len(files)==8
for p in files:
    data=p.read_bytes()
    previous=subprocess.check_output(["git","show","4b973c1d:"+p.as_posix()])
    if previous.startswith(b"version https://git-lfs"):
        digest=re.search(rb"sha256:([a-f0-9]+)",previous)[1].decode()
        if sha256(data).hexdigest()!=digest:
            storage=Path(subprocess.check_output(["git","rev-parse","--git-common-dir"]).decode().strip())
            data=(storage/"lfs"/"objects"/digest[:2]/digest[2:4]/digest).read_bytes()
        assert sha256(data).hexdigest()==digest
    else:
        data=previous
    dest=out/p.name
    if dest.exists():
        assert dest.read_bytes()==data
    else:
        dest.write_bytes(data)
print("Verified",len(files),"original files")


from collections import Counter
from struct import iter_unpack
kept=0
for p in files:
    original=(out/p.name).read_bytes()
    current=p.read_bytes()
    assert b"m_IndexFormat: 0" in original
    def split(data):
        part=re.search(rb"(?m)^  m_IndexBuffer: ([0-9a-f]+)",data)
        return data[:part.start(1)],data[part.end(1):],Counter(iter_unpack("<HHH",bytes.fromhex(part[1].decode())))
    assert split(original)==split(current),p.name
    kept+=sum(split(current)[2].values())
print("Verified",kept,"oriented triangles. All non-index data identical.")
