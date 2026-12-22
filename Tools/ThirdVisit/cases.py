"""Split before looking. Use persistent Unity hierarchy paths (with sibling indices) or fieldbook IDs, never test outcomes."""
import hashlib, sys, csv
from pathlib import Path
here=Path(__file__).resolve().parent
def rank(family,key):
    return hashlib.sha256(('61aa36d3|Cassie|'+family+'|'+key).encode()).hexdigest()
def split(family,keys):
    keys=sorted(set(keys),key=lambda k:rank(family,k))
    assert len(keys)>=2, 'Add independent pose or view for a singleton'
    return {k:'work' if i<max(1,len(keys)//5) else 'reserved' for i,k in enumerate(keys)}
if __name__=='__main__':
    with open(here.parent/'Visit/Sites.tsv',encoding='utf-8-sig') as src:
        keys=[s['id'] for s in csv.DictReader(src,delimiter='\t')]
    assert len(set(keys))==len(keys)
    rows=['family\tkey\trole']
    for fam,ids in [('field',keys),('moon',[f'{m}-{p}' for m in ('Chalk','Rust','Ice') for p in range(6)]),('landing',[f'car{i}-leg{j}' for i in range(2) for j in range(4)])]:
        chosen=split(fam,ids) if fam=='field' else {k:('work' if k in ['Chalk-0','car0-leg0'] else 'reserved') for k in ids}
        rows.extend(f'{fam}\t{k}\t{v}' for k,v in chosen.items())
    out=here/'Cases.tsv'
    data=('\n'.join(rows)+'\n').encode()
    if out.exists(): assert out.read_bytes()==data, 'Case drift'
    else: out.write_bytes(data)
    print(len(keys),hashlib.sha256(data).hexdigest())
