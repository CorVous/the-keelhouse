"""Desktop water ablation diagnostics. All renderer exclusions are temporary."""
from pathlib import Path
from statistics import median, quantiles
import shutil, re
t=Path(__file__).resolve().parent
o=t/'Output'/'Ripple'
e=t/'Evidence'/'Ripple'
e.mkdir(exist_ok=True)
report=o.with_suffix('.txt').read_text(encoding='utf-8-sig')
assert all(x in report for x in ['same = True','restored = True','isDirty = False'])
assert re.search(r'activeUndo = (\d+), afterUndo = \1,',report)
(e/'Run.txt').write_text(report,encoding='utf-8')
def rows(f):return [s.split('\t') for s in (o/f).read_text(encoding='utf-8-sig').splitlines()]
px=rows('Pixels.tsv')
raw=rows('Probe.tsv')
assert len(raw)==4*8*3*40 and len(set(tuple(v[:4]) for v in raw))==len(raw)
assert len(px)==32
out=['site\tmode\tn\tpeak\tdelta8\tdelta32\tp50\tp95\tpass0\tpass1\tpass2\tms_saved']
def passes(site,mode):
    runs=[[float(x[-1]) for x in raw if x[:3]==[site,mode,str(p)] and int(x[3])>=3] for p in range(3)]
    assert all(len(s)==37 for s in runs)
    return sum(runs,[]),list(map(median,runs))
for site,mode,*pixels in px:
    data,vals=passes(site,mode)
    ref=[(a+b)/2 for a,b in zip(passes(site,'Control')[1],passes(site,'Return')[1])]
    measurements=[median(data),quantiles(data,n=20,method='inclusive')[-1],*vals,median([r-v for r,v in zip(ref,vals)])]
    out.append('\t'.join([site,mode,*pixels,*[f'{x:.3f}' for x in measurements]]))
    print(site,mode,pixels[-2],out[-1].split('\t')[-1])
(e/'Summary.tsv').write_text('\n'.join(out)+'\n',encoding='utf8')
for f in o.iterdir():
    if f.suffix=='.tsv' or f.name.endswith('Control.jpg'):shutil.copyfile(f,e/f.name)

