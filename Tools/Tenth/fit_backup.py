from pathlib import Path
import subprocess
folder=Path('Assets/Nightjar/Keelhouse/Longview')
back=Path("Tools/Tenth/Output/ReachBackup")
back.mkdir(exist_ok=True)
files=sorted(folder.glob("Reach *.asset"))
assert len(files)==10
assert not subprocess.check_output(['git','status','--porcelain','--',str(folder)])
for f in files:
 p=back/f.name
 if p.exists():assert p.read_bytes()==f.read_bytes()
 else:p.write_bytes(f.read_bytes())
print(len(files), sum(f.stat().st_size for f in files))
