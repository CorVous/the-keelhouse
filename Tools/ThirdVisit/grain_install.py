"""Install or revert the prepared and inspected set. Reject edits outside the measured hashes."""
from pathlib import Path
import sys, hashlib
O=Path(__file__).resolve().parent/'Output'/'Grain'
mode=sys.argv[1]
assert mode in ['Install','Revert','Check']
jobs=[]
def digest(b):return hashlib.sha256(b).hexdigest()
for row in (O/'Files.tsv').read_text().splitlines():
    path,before,after=row.split('\t')
    p=Path(path)
    assert p.resolve().is_relative_to(Path('Assets/Nightjar').resolve())
    assert p.suffix=='.shader' or path=='Assets/Nightjar/DeckGrain.cginc'
    a=(O/(p.name+'.old')).read_bytes()
    b=(O/(p.name+'.new')).read_bytes()
    assert digest(a)==before and digest(b)==after and a!=b
    if mode=='Revert':a,b=b,a
    assert p.read_bytes()==(b if mode=='Check' else a),path
    jobs.append((p,b))
assert len({p for p,_ in jobs})==11
for path,blob in jobs:
    if mode!='Check':path.write_bytes(blob)
    assert path.read_bytes()==blob
    print(mode,path)
