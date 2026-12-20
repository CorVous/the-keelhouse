"""Controlled tests of material variants, separate from the scored route."""
from pathlib import Path
import csv, sys, subprocess
here=Path(__file__).resolve().parent
out=here/'Output'
src=here/'Costs'
e=here/'Evidence'/'Coatings'
trials=dict(LightCost=4608, SurfaceCost=5040)
if sys.argv[1:]==['prepare']:
    subprocess.run([sys.executable,'-B',str(here/'timing.py'),'prepare','Crosshead'],check=True)
    template=(out/'CrossheadD.cs.txt').read_text(encoding='utf-8-sig')
    head=template[:template.index(' {\n  results.Clear();')]
    tail=template[template.index(' }finally{scope?.Dispose()'):]
    turn=(src/'Turn.cs.txt').read_text()
    for name in trials:
        body=(src/'Materials.cs.txt').read_text()+(src/(name+'.cs.txt')).read_text()+(src/'Compare.cs.txt').read_text().replace('SHORT_ORDER','shortViews' if name=='LightCost' else 'shortViews.Reverse()').replace('N_FRAMES','48' if name=='LightCost' else '60')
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
summary=[('trial','location','mode','n','p50_ms','p95_ms','max_ms','first_p50_ms','second_p50_ms','third_p50_ms','fourth_p50_ms')]
frames=[('trial','location','mode','max_rgb_delta','pixels_gt_8','pixels_gt_32','mean_abs_channel_delta')]
details=[]
for name,count in trials.items():
    p=out/name
    report=(out/(name+'.txt')).read_text()
    for flag in ['same = True','isDirty = False','restored = True',f'results = {count} ']:
        assert flag in report,(name,flag)
    details.append([name,report.strip()])
    rows=list(csv.reader((p/'Probe.tsv').open(),delimiter='\t'))
    assert len(rows)==count
    assert set(r[0] for r in rows)=={'Pier','ReverseCrest','Backwash'}
    for key,mode in dict.fromkeys(tuple(r[:2]) for r in rows):
        # Three frames to fill the pipeline. Keep long intervals including the drain.
        data=np.array([r[2:] for r in rows if r[:2]==[key,mode] and int(r[3])>=3],float)
        med=[np.median(data[data[:,0]==i,3]) for i in sorted(set(data[:,0]))]
        q=[*np.percentile(data[:,3],[50,95,100]),*med]
        summary.append([name,key,mode,len(data),*[f'{x:.4f}' for x in q],*['']*(4-len(med))])
        if mode!='Standard':
            base='Standard'
            def frame(label):
                return np.array(Image.open(p/(key+label+'.jpg')),dtype=np.int16)
            delta=np.abs(frame(mode)-frame(base))
            d=delta.max(axis=2)
            frames.append([name,key,mode,d.max(),(d>8).sum(),(d>32).sum(),f'{delta.mean():.6f}'])
save('Turns.tsv',summary)
save('Frames.tsv',frames)
save('Restore.tsv',details)

water=list(csv.reader((out/'SurfaceCost'/'Surface.tsv').open(),delimiter='\t'))
assert water and all(len(v)==4 and v[2:]==['',''] for v in water)
save('Water.tsv',[['material','shader','nonzero_or_missing','assigned_map'],*water])
