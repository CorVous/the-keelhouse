"""Compare editor captures with the first normal and a second untouched control."""
from pathlib import Path
from collections import defaultdict
from statistics import median,mean
from PIL import Image
import csv, shutil, numpy as np
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence'/'RainCosts'
def read(p):
    return list(csv.reader(p.open(encoding='utf-8-sig'),delimiter='\t'))
def write(p,names,rows):
    with p.open('w',newline='') as f:
        wr=csv.writer(f,delimiter='\t',lineterminator='\n')
        wr.writerow(names.split())
        wr.writerows(rows)
for key,n in [('RainCost',3744),('TwinCost',1620),('DropCost',5280),('WeftCost',3264),('WarpCost',3456),('WarpHold',4032)]:
    p=o/key
    dest=e/key
    dest.mkdir(parents=True,exist_ok=True)
    status=(o/(key+'.txt')).read_text()
    assert all(s in status for s in ['restored = True','same = True','isDirty = False','results = '+str(n)])
    (dest/'Status.txt').write_text(status)
    rows=read(p/'Probe.tsv')
    assert len(rows)==n
    for f in p.glob('*.tsv'):
        shutil.copyfile(f,dest/f.name)
    times=defaultdict(list)
    for site,mode,run,i,cpu,interval in rows:
        assert int(i)==len(times[site,mode,int(run)])
        times[site,mode,int(run)].append(float(interval))
    expected={'TwinCost':54,'WeftCost':68,'WarpCost':54,'WarpHold':64}.get(key,48)
    assert {len(v) for v in times.values()}=={expected}
    keys=list(dict.fromkeys((s,m) for s,m,r in times))
    runs=sorted(set(k[2] for k in times))
    summary=[]
    first,last=keys[0][1],keys[-1][1]
    for site,mode in keys:
        inclusive=[mean(times[site,mode,r]) for r in runs]
        ref=[.5*(mean(times[site,first,r])+mean(times[site,last,r])) for r in runs]
        gains=np.array(ref)-inclusive
        summary.append([site,mode,*np.round([mean(inclusive),median(gains),min(gains),max(gains),*inclusive],5)])
    write(dest/'Inclusive.tsv','site mode mean medianGain minGain maxGain '+' '.join('turn'+str(i) for i in runs),summary)
    if key=='RainCost':
        for s in ['Rain','Water_Down']:shutil.copyfile(p/(s+'.jpg'),dest/(s+'.jpg'))
        continue
    notes=[]
    for site,mode in keys:
        def frame(m):
            if key=='TwinCost':return np.array(Image.open(p/(site+m+'.jpg')),dtype=np.int16)
            return np.fromfile(p/(site+m+'.rgb'),dtype=np.uint8).reshape(1080,1920,3).astype(np.int16)
        for yaw in (['','-11','11'] if key.startswith('Warp') else ['']):
            peak=np.abs(frame(first+yaw)-frame(mode+yaw)).max(axis=2)
            notes.append([site+yaw,mode,round(peak.mean(),6),peak.max(),(peak>8).sum(),(peak>32).sum()])
            if key.startswith('Warp') and yaw=='' and mode!='normal2':
                shutil.copyfile(p/(site+mode+'.jpg'),dest/(site+mode+'.jpg'))
    write(dest/'Difference.tsv','view variant meanPeak maxPeak pixelsOver8 pixelsOver32',notes)
    for item in notes:print(*item)

