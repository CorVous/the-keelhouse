"""Recount camera controls and measured differences on the actual build profiles."""
import csv, re, shutil, collections
from pathlib import Path
T=Path(__file__).resolve().parent
O=T/'Output'
E=T/'Evidence/Camber'
def table(p):
 with p.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
for name in ('Camber','CamberPilot','CamberCheck'):
 summary=(O/(name+'.txt')).read_text(encoding='utf-8-sig')
 assert all(x in summary for x in ('same = True','isDirty = False','restored = True','reverted = 0','Count = 1370'))
 assert re.search(r'activeUndo = (\d+), afterUndo = \1\b',summary)
 shutil.copyfile(O/(name+'.txt'),E/(name+'.txt'))
 d=O/name
 assert (d/'Ownership.tsv').read_bytes()==(O/'Camber/Ownership.tsv').read_bytes()
 if name=='Camber':
  shutil.copyfile(d/'Ownership.tsv',E/'Ownership.tsv')
  continue
 label=name[6:]
 for f in ('Cuts','Views','Tops'):
  shutil.copyfile(d/(f+'.tsv'),E/(label+f+'.tsv'))
 cuts=table(d/'Cuts.tsv')
 assert all(int(x['shots'])==75924 and int(x['misses'])==0 for x in cuts)
 assert cuts[1]['id']=='5' and float(cuts[1]['maxDelta'])==0
 rows=table(d/'Views.tsv')
 if label=='Pilot':
  assert len(rows)==6
  continue
 assert cuts[:3]==table(E/'PilotCuts.tsv')
 assert len(cuts)==6 and len(rows)==213 and len({x['case'] for x in rows})==len(rows)
 assert all(x['visible'] in ('True','False') for x in rows)
 assert all((x['visible']=='True')==(min(int(x['originalHidden']),int(x['correctedHidden']))>120) for x in rows)
 force,=[x for x in rows if x['case']=='Forced']
 print('Forced',force)
 groups=collections.defaultdict(list)
 for x in rows:
  group=re.sub(r'[0-9]','',x['case'])
  groups[(group,x['id'])].append(x)
 with (E/'Summary.tsv').open('w',encoding='utf8',newline='') as stream:
  out=csv.writer(stream,delimiter='\t',lineterminator='\n')
  out.writerow('route profile count visible hidden peakChange peakRedraw peakAutoDifference peakPose'.split())
  for (route,k),cases in groups.items():
   v=sum(x['visible']=='True' for x in cases)
   r=[route,k,len(cases),v,len(cases)-v,*[max(int(x[key]) for x in cases) for key in ['corrected','redraw','autoOriginal']],max(cases,key=lambda x:int(x['corrected']))['case']]
   print(*r)
   out.writerow(r)
 for p in d.glob('*.jpg'):shutil.copyfile(p,E/p.name)

