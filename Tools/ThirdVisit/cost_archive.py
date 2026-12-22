"""Archive timings and raw-frame difference counts. Run after both probes and chalk.cjs."""
from pathlib import Path
import shutil, numpy as np
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence'/'TarnCosts'
for key,n in [('HarbourCost',5832),('LensCost',3456),('ChalkExport',0)]:
    p=o/key
    out=e/key
    out.mkdir(parents=True,exist_ok=True)
    if n:
        status=(o/(key+'.txt')).read_text()
        assert all(s in status for s in ['restored = True','same = True','isDirty = False','results = '+str(n)])
        (out/'Status.txt').write_text(status)
        assert len((p/'Probe.tsv').read_text().splitlines()) in (n,n+1)
    for f in p.glob('*.tsv'):
        shutil.copyfile(f,out/f.name)
p=o/'LensCost'
out=e/'LensCost'
rows=['site\tvariant\tmeanPeak\tmaxPeak\tpixelsOver8\tpixelsOver32']
for site in ['Pier','ReverseCrest','Backwash']:
    def load(name):
        return np.fromfile(p/(site+name+'.rgb'),dtype=np.uint8).reshape(1080,1920,3).astype(np.int16)
    ref=load('Standard')
    for mode in ['Recoded','Repeat','Share','Early','Once']:
        peak=np.abs(ref-load(mode)).max(axis=2)
        rows.append('\t'.join(map(str,[site,mode,round(peak.mean(),5),peak.max(),(peak>8).sum(),(peak>32).sum()])))
for mode in ['Standard','Share']:
    shutil.copyfile(p/('Backwash'+mode+'.jpg'),out/('Backwash'+mode+'.jpg'))
print(*rows,sep='\n')
(out/'Frame.tsv').write_text('\n'.join(rows)+'\n')

