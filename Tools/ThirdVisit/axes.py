"""Controlled tests of material variants, separate from the scored route."""
from pathlib import Path
import csv, sys, subprocess
here=Path(__file__).resolve().parent
out=here/'Output'
src=here/'Costs'
e=here/'Evidence'/'Coatings'
trials=dict(Axes=4320)
if sys.argv[1:]==['prepare']:
    subprocess.run([sys.executable,'-B',str(here/'timing.py'),'prepare','Crosshead'],check=True)
    template=(out/'CrossheadD.cs.txt').read_text(encoding='utf-8-sig')
    head=template[:template.index(' {\n  results.Clear();')]
    tail=template[template.index(' }finally{scope?.Dispose()'):]
    turn=(src/'Turn.cs.txt').read_text()
    for name in trials:
        body=(src/'Materials.cs.txt').read_text().replace('new[]{"Works","Keelhouse","KeelPools","KeelRunoff","KeelSea"}','new[]{"Works"}')+(src/'Axes.cs.txt').read_text()
        code=(head+turn+body+tail).replace('Tools/Visit/Output/bench/Output/CrossheadD','Tools/ThirdVisit/Output/'+name)
        (out/(name+'.cs.txt')).write_text(code,encoding='utf8')
    sys.exit()
assert sys.argv[1:]==['audit']
from PIL import Image
import numpy as np
e.mkdir(exist_ok=True)
def save(file,rows):
    with (e/file).open('w',encoding='utf8',newline='') as fp:
        csv.writer(fp,delimiter='\t',lineterminator='\n').writerows(rows)
p=out/'Axes'
report=(out/'Axes.txt').read_text()
for flag in ['same = True','isDirty = False','restored = True','results = 4320 ']:
    assert flag in report,flag
assert (p/'Format.txt').read_text()=='RGB24'
cars=(p/'Cars.tsv').read_text().splitlines()
print('vehicle renderers',len(cars),cars[:1])
save('AxesRestore.tsv',[[report.strip()],*([r] for r in cars[:1])])
rows=list(csv.reader((p/'Probe.tsv').open(),delimiter='\t'))
assert len(rows)==4320
summary=[('location','mode','n','p50_ms','p95_ms','max_ms',*(f'pass{i}_p50_ms' for i in range(6)))]
for key,mode in dict.fromkeys(tuple(r[:2]) for r in rows):
    d=np.array([r[2:] for r in rows if r[:2]==[key,mode] and int(r[3])>=3],float)
    assert len(d)==270
    q=[*np.percentile(d[:,3],[50,95,100]),*[np.median(d[d[:,0]==i,3]) for i in range(6)]]
    summary.append([key,mode,len(d),*[f'{x:.4f}' for x in q]])
save('AxesTurns.tsv',summary)
keys=[f[:-8] for f in (p/'Frames.tsv').read_text().splitlines() if f.endswith('Standard')]
assert len(keys)==12+3*bool(cars)
frames=[('location','mode','max_delta','gt_4','gt_8','gt_16','mean_abs','stable_max','stable_gt_8')]
for key in keys:
    def frame(label):
        return np.fromfile(p/(key+label+'.rgb'),np.uint8).reshape(1080,1920,3)[::-1]
    base=frame('Standard').astype(np.int16)
    stable=((base==frame('Repeat'))&(base==frame('Control'))).all(axis=2)
    for mode in ['Control','Dominant','Repeat']:
        img=frame(mode)
        delta=np.abs(img-base)
        m=delta.max(axis=2)
        frames.append([key,mode,m.max(),*(int((m>n).sum()) for n in (4,8,16)),f'{delta.mean():.6f}',m[stable].max(),(m[stable]>8).sum()])
        if mode=='Dominant':
            Image.fromarray(img).save(p/(key+'.jpg'),quality=94)
save('AxesFrames.tsv',frames)

