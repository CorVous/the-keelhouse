from pathlib import Path
import subprocess,re
from hashlib import sha256
source=Path("Assets/Nightjar/Keelhouse/Quarters")
out=Path("Tools/Tenth/Output/DowelBackup")
out.mkdir(exist_ok=True)
files=sorted(source.glob("Range *.asset"))
assert len(files)==13
for p in files:
    data=p.read_bytes()
    previous=subprocess.check_output(["git","show","de5382ad:"+p.as_posix()])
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
