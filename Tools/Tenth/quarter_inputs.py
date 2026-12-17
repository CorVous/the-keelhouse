import hashlib,sys,collections,re
from pathlib import Path
sys.path.insert(0,'Tools')
from Range.verify import split,git
D=Path('Tools/Tenth/Output/Study')
scene='Assets/Scenes/Keelhouse.unity'
before=Path(scene).read_bytes()
D.mkdir(parents=True,exist_ok=True)
p=D/'Before.unity'
if not p.exists():p.write_bytes(before)
assert p.read_bytes()==before
print(hashlib.sha256(before).hexdigest())
x=split(before)
base=split(git('show','861674b8:'+scene))
dirty={k for k in base if x.get(k)!=base[k]}
print(len(x),len(base),collections.Counter(k[0]for k in dirty))
assert base.keys()==x.keys()
refs={int(i)for k,d in x.items() if k[0]in (114,95,111)for i in re.findall(rb'\{fileID: (\d+)\}',d)}
def go(key):return int(re.search(rb'm_GameObject: {fileID: (\d+)}',x[key])[1])
deny=refs|{go(k) for k in x if k[0]in(4,23,33)and k[1]in refs}

files={int(re.search(rb'm_GameObject: {fileID: (\d+)}',d)[1]):k[1]for k,d in x.items()if k[0]==33 and b'm_GameObject:' in d}
denied={files[ob] for ob in files if ob in deny}
print('Deny MeshFilters',len(denied))
(D/'Reserved.tsv').write_text(''.join(str(i)+'\n'for i in sorted(denied)),newline='\n')
