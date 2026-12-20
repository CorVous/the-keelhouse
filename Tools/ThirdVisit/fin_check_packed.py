"""Confirm the built, restored output matches the face recipe including all attributes."""
import sys,hashlib,base64
from pathlib import Path
import numpy as np
from gallery_pairs import read,close,o
assert o.name=='FinRestored'
t=o.parent.parent
def load(key):
 return np.fromfile(o.parent/'FinPacked'/(key+'.bin'),read(key).dtype).reshape(-1,3)
rows=['name\tbefore\tafter\tdeleted\tresidualPairs\tverified']
total=[0,0,0]
for line in (t/'Enamel.faces').read_text().splitlines():
    key,digest,indices=line.split('\t')
    old=load(key);new=read(key)
    expect=base64.b64encode(hashlib.sha256(old['pos'].astype('<f4').tobytes()+old['id'].astype('<i4').tobytes()).digest()).decode()
    assert digest==expect
    gone=[int(i) for i in indices.split(',') if i]
    kept=np.delete(old,gone,axis=0)
    ok=kept.tobytes()==new.tobytes()
    c=len(close(new['pos'].astype(float),new['pos'].astype(float),True))
    if not ok:print('mismatch',key,len(old),len(kept),len(new))
    rows.append('\t'.join(map(str,[key,len(old),len(new),len(gone),c,ok])))
    total[0]+=len(old);total[1]+=len(new);total[2]+=c
print(len(rows)-1,'profiles',total)
(o/'Installed.tsv').write_text('\n'.join(rows)+'\n')
assert len(rows)==39 and all(row.endswith('True') for row in rows[1:]) and total==[7617,5553,7]

