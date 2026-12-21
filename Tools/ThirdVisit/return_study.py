"""Trace the north ramp from the reserved Watch exposure. Keep geometry samples separate from pixel tests."""
from pathlib import Path
import csv,shutil,sys,re
T=Path(__file__).resolve().parent
O=T/'Output'
E=T/'Evidence/Bundlefef7dfc0/Return'
def read(p):
 with p.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
def prepare():
 s=(O/'SextantExposure.cs.txt').read_text(encoding='utf8')
 front=s[:s.index('  var sampleLog=')]
 end=s[s.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
 body=(T/'ReturnSurvey.cs.txt').read_text(encoding='utf8')
 for name in ('ReturnSurvey','ReturnAim','ReturnProbe'):
  snippet=body if name=='ReturnSurvey' else body[:body.index('  void inspectR(')]+(T/(name+'.cs.txt')).read_text(encoding='utf8')
  code=(front+snippet+end).replace('Output/SextantExposure','Output/'+name)
  target=O/(name+'.cs.txt')
  if target.exists():assert code.split()==target.read_text(encoding='utf8').split()
  target.write_text(code,encoding='utf8')
def audit():
 import numpy as np
 from PIL import Image
 E.mkdir(parents=True,exist_ok=True)
 for file in ('SpanRoster.tsv','SoundingRay.tsv'):shutil.copyfile(O/file,E/file)
 inventory=read(E/'SpanRoster.tsv')
 assert len(inventory)==115
 assert [q['name'] for q in inventory if q['role']=='work']==['North return deck']
 assert sum(q['role']=='reserve' for q in inventory)==98
 assert sum(q['role']=='unpaired' for q in inventory)==16
 for name,renders in [('ReturnSurvey',40),('ReturnAim',7),('ReturnProbe',9)]:
  msg=(O/(name+'.txt')).read_text(encoding='utf8')
  assert all(k in msg for k in ('same = True','isDirty = False','restored = True','reverted = 0',f'built = {renders},')),msg
  assert re.search(r'activeUndo = (\d+), afterUndo = \1\b',msg)
  shutil.copyfile(O/(name+'.txt'),E/(name+'.txt'))
  for p in (O/name).glob('*.tsv'):
   if p.name in ['States.tsv','Groups.tsv','Approaches.tsv','Floors.tsv']:shutil.copyfile(p,E/(name+p.name))
 floor=read(E/'ReturnSurveyFloors.tsv')
 assert len(floor)==3735 and all(int(q['contact'])>0 and abs(float(q['deviation']))<.00001 for q in floor)
 assert len({(q['label'],q['x'],q['z'],q['lane']) for q in floor})==3735
 views=read(E/'ReturnSurveyApproaches.tsv')
 assert len(views)==8*242 and all(int(q['redraw'])==0 for q in views)
 for key,expected in [('Watch',0),('Near',242),('Opposite',242)]:
  a=[q for q in views if q['pose']==key]
  assert len(a)==242 and sum(int(q['deckPixels'])>0 for q in a)==expected
 for key in ['Near','Eyes','Reverse','Opposite','Under','Intake','Side']:
  shutil.copyfile(O/'ReturnSurvey'/(key+'.jpg'),E/(key+'.jpg'))
 p=O/'ReturnProbe'
 def image(name):
  return np.asarray(Image.open(p/(name+'.jpg')),dtype=np.int16)
 original=image('Automatic')
 lines=['pose\tjpegDifference60\tpeakVsReference\tanyDifferenceVsReference']
 for name in ['Automatic','WithoutOcclusion','Forced','Separate','Unbound','Restored']:
  changed=np.abs(original-image(name)).sum(axis=2)>60
  vs=np.abs(image(name)-(image('Forced') if name in ('Forced','Separate','Unbound') else original)).sum(axis=2)
  lines.append(f'{name}\t{changed.sum()}\t{vs.max()}\t{np.count_nonzero(vs)}')
  assert vs.max()<=60
  if name in ('Forced','Separate','Unbound'):
   assert np.array_equal(changed,np.abs(original-image('Forced')).sum(axis=2)>60) and changed.sum()>120
  else:assert not changed.any()
 for name in ['Automatic','Forced','Tight']:shutil.copyfile(p/(name+'.jpg'),E/(name+'.jpg'))
 (E/'Probe.tsv').write_text('\n'.join(lines)+'\n',encoding='utf8')
 print(*lines,sep='\n')
 print('Max floor deviation',max(abs(float(q['deviation'])) for q in floor))
if __name__=='__main__':
 if not __debug__:raise RuntimeError('Use assertions')
 if len(sys.argv)==1:prepare()
 else:audit()
