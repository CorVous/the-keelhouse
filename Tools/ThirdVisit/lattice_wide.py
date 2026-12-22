"""Independent wide-angle verification. No further geometry changes between selection and test."""
from pathlib import Path
import sys,csv,shutil
t=Path(__file__).resolve().parent
o=t/'Output'
case='LatticeWide'
p=o/case
if 'check' not in sys.argv:
 s=(o/'LatticeSky.cs.txt').read_text(encoding='utf-8-sig')
 for a,b in [('LatticeSky',case),('foreach(var held9 in new[]{false,true})','foreach(var held9 in new[]{false})'),
  ('165,192,235,104,63,321','132,156,189,221,277,344'),
  ('1.65f,9.25f,42f,1.7f,-2.45f,5','1.46f,3.21f,1.93f,27.8f,-1.75f,6.7f'),
  ('104,93,80,95,112,70','114,119,112,115,108,118'),
  ('QualitySettings.lodBias=trial9==2&&!held9||trial9==3&&held9||trial9==5?2f:1f;','QualitySettings.lodBias=1f;')]:
  assert a in s,a
  s=s.replace(a,b)
 (o/(case+'.cs.txt')).write_text(s,encoding='utf-8')
 sys.exit()
e=t/'Evidence'/'Lattice'/'Wide'
e.mkdir(parents=True,exist_ok=True)
def read(f):return list(csv.DictReader(f.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
report=p.with_suffix('.txt')
assert all(tag in report.read_text(encoding='utf-8-sig') for tag in ['same = True','isDirty = False','restored = True','built = 1104'])
shutil.copy(report,e/'Restore.txt')
trips=read(p/'First'/'Trips.tsv')
assert len(trips)==48 and all(int(r['residual'])==0 and r['bias']=='1' for r in trips)
assert not {r['azimuth'] for r in trips}.intersection(r['yaw'] for r in read(e.parent/'Sky'/'Transitions.tsv'))
assert not {r['azimuth'] for r in trips}.intersection(r['azimuth'] for r in read(e.parent/'Probe'/'Probe.tsv'))
shutil.copy(p/'First'/'Trips.tsv',e)
assert read(p/'Verified.tsv')==read(e.parent/'Sky'/'Verified.tsv')
for id in ['314','315']:
 group=[r for r in trips if r['code']==id]
 assert len(group)==24 and len({(r['azimuth'],r['travel'],r['offset']) for r in group})==24
 print(id,'visible',sum(int(r['visible'])>0 for r in group),'over 120 whole image',sum(int(r['all_pop'])>120 for r in group))
 print('sum,max',[(k,sum(int(r[k]) for r in group),max(int(r[k]) for r in group)) for k in ['visible','travel_pop','all_pop']])
 worst=max([r for r in group if r['offset']=='-1'],key=lambda r:int(r['travel_pop']))
 print('example',worst['azimuth'],worst['travel'],worst['eye'])
 for kind in ['local','far']:
  shutil.copy(p/'First'/(id+'_'+worst['azimuth']+'_'+worst['travel']+kind+'.jpg'),e)

