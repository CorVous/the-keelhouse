"""Compare saved Inland walks and sightlines with prior results, retaining negative controls."""
from pathlib import Path
import shutil,csv,statistics
from PIL import Image
import numpy as np
t=Path(__file__).resolve().parent
out=t/'Output'
dest=t/'Evidence'/'Inland'
def read(stage,kind):
 return list(csv.reader((out/('Inland'+stage)/(kind+'.tsv')).open(),delimiter='\t'))
def data(stage,kind):
 return (out/('Inland'+stage)/(kind+'.tsv')).read_bytes()
def retain(stage,keys):
 folder=dest/stage
 folder.mkdir(parents=True,exist_ok=True)
 for file in (out/('Inland'+stage)).iterdir():
  if file.suffix in ('.hash','.tsv') or (file.suffix=='.jpg' and (file.stem in keys or keys=='*')):
   shutil.copyfile(file,folder/file.name)
tasks=[r[0] for r in csv.reader((t/'InlandCases.tsv').open(),delimiter='\t')][1:]
assert len(set(tasks))==11
assert [len(read(s,'Walk')) for s in ['Pilot','Banks','Trace','Guide','Trial','Save','After']]==[12,66,82,156,156,156,156]
for stage in ['Trial','Save','After']:
 for k in ['Walk','Joints','Drifts','Cameras','Path']:
  assert data('Guide',k)==data(stage,k),(stage,k)
 assert data('Trial','Checks')==data(stage,'Checks')
for k in ('Inlays','Ties','Icons'):
 assert data('Save',k)==data('Trial',k)
assert len(read('After','Checks'))==6 and all(r[-1]=='0' for r in read('After','Checks'))
assert len(read('Trial','Ties'))==12 and min(int(r[2]) for r in read('Trial','Ties'))>0
assert len(read('Trial','Inlays'))==21
before=read('Banks','Walk');after=read('After','Walk')
assert {r[0] for r in before if float(r[6])>.005}=={'SoundCROWN'}
assert {r[0] for r in read('Trace','Walk') if int(r[4])>0}=={'SoundCROWN'}
assert [r for r in after if int(r[4]) or int(r[5])]==[]
assert len(read('After','Drifts'))==1 and read('After','Drifts')[0][:4]==['SoundLOCKWATERTall','-0.38','1','901']
assert abs(max(float(r[6]) for r in after)-.009446226)<1e-7
assert max(float(r[7]) for r in after)<.034
assert all(float(r[6])<1e-8 for r in after if 'Tall' not in r[0])
summ=[['Stop','m','seconds_at_3m_s','walks','moves','max_drift_m','max_step_m']]
for task in tasks:
 group=[r for r in after if r[0] in (task,task+'Tall')]
 assert len(group)==(24 if task.endswith('CROWN') else 12)
 for who in (task,task+'Tall'):
  assert all(any(r[:3]==[who,l,d] for r in group) for l in ['-0.38','0','0.38'] for d in ['1','-1'])
 if task!='SoundCROWN':
  assert all(r in after for r in before if r[0]==task)
 dist=float(next(r[8] for r in group if r[1:3]==['0','1']))
 summ.append([task,dist,round(dist/3,1),len(group),sum(int(r[3]) for r in group),max(float(r[6]) for r in group),max(float(r[7]) for r in group)])
pics=['SoundCROWNFirst','SoundCROWNUnder','SoundBELLOWSHub0','SoundBELLOWSFork1','SoundBELLOWSFork-1','SoundBELLOWSLeft','SoundBELLOWSStreet','SoundBELLOWSPortal','SoundBELLOWSOff1','SoundBELLOWSOff-1']
for s in ['Guide','Trial','Save','After','Pilot','Banks','Trace','Touch','Rail','Ink','Width','Map']:
 retain(s,'*' if s in ('After','Touch','Rail','Ink') else pics+['SoundCROWNExit','SoundCROWNElbow','SoundCROWNReturn'])
with (dest/'Stops.tsv').open('w',newline='') as f:csv.writer(f,delimiter='\t').writerows(summ)
def pixels(s,k):
 return np.asarray(Image.open(out/('Inland'+s)/(k+'.jpg')).convert('RGB'),dtype=np.int16)
with (dest/'Visibility.tsv').open('w',newline='') as f:
 w=csv.writer(f,delimiter='\t');w.writerow(['Name','changedOver32','trialVersusSavedOver32'])
 for k in pics:
  ref=pixels('Guide',k);trial=pixels('Trial',k);a=pixels('After',k)
  change=int((np.abs(a-ref).max(2)>32).sum())
  delta=int((np.abs(a-trial).max(2)>32).sum())
  w.writerow([k,change,delta]);print(k,change,delta)
print('walks',len(after),'moves',sum(int(r[3]) for r in after),'step',max(float(r[7]) for r in after))
for stage in ['Dark','Shape','Cut','Cast','Final']:
 retain(stage,'*' if stage in ('Cast','Dark','Final') else [])
for k in ('Path','Walk','Cameras','Joints','Drifts'):
 assert data('Final',k)==data('Guide',k)
for k in ('Panels','Cuts'):
 assert data('Cast',k)==data('Cut',k)==data('Shape',k)
panels=read('Cast','Panels')
assert len(panels)==3 and panels[1][2]==panels[2][2]
assert read('Final','Checks')==[r+['0'] for r in panels]+read('After','Checks')[3:]
assert len(read('Cast','Pose'))==30
cuts=read('Cast','Cuts')
assert len(cuts)==270 and {tuple(r[:2]) for r in cuts}=={(str(i),str(j)) for i in range(3) for j in range(90)}
assert all(int(r[2])==16 and abs(float(r[3])-.108564)<.0003 and .0229<float(r[4])<=float(r[5])<.0231 for r in cuts)
print('Crown',sum(int(r[2]) for r in cuts),'probes, 45 pairs by 3 profiles')

