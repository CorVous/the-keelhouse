"""Controlled tests of three difficult turns, separate from the scored route."""
from pathlib import Path
import csv, sys, subprocess
here=Path(__file__).resolve().parent
out=here/'Output'
src=here/'Costs'
e=here/'Evidence'/'Costs'
trials=dict(GaugeCost=2208, CurrentCost=2592, DrawOrder=4320, SmallParts=1944)
if sys.argv[1:]==['prepare']:
    subprocess.run([sys.executable,'-B',str(here/'timing.py'),'prepare','Crosshead'],check=True)
    template=(out/'CrossheadD.cs.txt').read_text(encoding='utf-8-sig')
    head=template[:template.index(' {\n  results.Clear();')]
    tail=template[template.index(' }finally{scope?.Dispose()'):]
    turn=(src/'Turn.cs.txt').read_text()
    for name in trials:
        body=(src/(name+'.cs.txt')).read_text()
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
summary=[('trial','location','mode','n','p50_ms','p95_ms','max_ms','first_p50_ms','second_p50_ms','third_p50_ms')]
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
        summary.append([name,key,mode,len(data),*[f'{x:.4f}' for x in q],*['']*(3-len(med))])
        if name in ['DrawOrder','SmallParts']:
            base='Normal' if name=='DrawOrder' else 'Base'
            def frame(label):
                return np.array(Image.open(p/(key+label+'.jpg')),dtype=np.int16)
            delta=np.abs(frame(mode)-frame(base))
            d=delta.max(axis=2)
            frames.append([name,key,mode,d.max(),(d>8).sum(),(d>32).sum(),f'{delta.mean():.6f}'])
save('Turns.tsv',summary)
save('Frames.tsv',frames)
save('Restore.tsv',details)

rows=list(csv.reader((out/'CurrentCost'/'Actual.tsv').open(),delimiter='\t'))
groups={}
for key,_,material,shader,_,tri,dist,*other in rows:
    pair=groups.setdefault((key,shader,material,'far' if float(dist)>1600 else 'near'),[0,0])
    pair[0]+=1
    pair[1]+=int(tri)
save('Estimate.tsv',[('location','shader','material','bounds_1600m','renderers','tri_first_submesh')]+
     [(*k,*v) for k,v in sorted(groups.items())])

