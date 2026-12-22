"""Measure any shift of the defect from local levels into the district change."""
from pathlib import Path
import sys,shutil,hashlib
t=Path(__file__).resolve().parent
o=t/'Output'
dest=t/'Evidence/Crown'
def data(key):
 rows=[line.split('\t') for line in (o/key/'District.tsv').read_text(encoding='utf-8-sig').splitlines()]
 assert all(len(z)==4 and int(z[3])==0 for z in rows)
 return {(z[0],z[1]):int(z[2]) for z in rows}
ref=data('CrownBefore')
moving=data('CrownAfter')|data('CrownReserve')
trial=data('HaunchTrial')
assert len(moving)==len(trial)==28 and trial.keys()==moving.keys()
for group in [list(ref),sorted(set(trial)-set(ref))]:
 print(len(group),[(sum(a[k] for k in group),max(a[k] for k in group)) for a in (moving,trial)])
print('Increases',[(k,moving[k],trial[k]) for k in trial if trial[k]>moving[k]+5])
assert sum(trial.values())<sum(moving.values())*.5 and max(trial.values())<200
if '--trial' in sys.argv:
 asset=Path('Assets/Nightjar/Keelhouse/Quarters/Range 03.asset')
 assert hashlib.sha256(asset.read_bytes()).hexdigest()=='f7ca9f2cd570a16badd935001b3e952495d3de8c3aabfee519200349a77d61f4'
 shutil.copyfile(asset,o/'Haunch/Prior.asset')
 (o/'HaunchTrial/Passed.txt').write_text('28 comparisons')
 sys.exit()
active=data('HaunchSaved')
assert trial.keys()==active.keys()
assert (o/'HaunchSaved/Active.txt').read_text()==(o/'HaunchTrial/Active.txt').read_text()
print('Largest delta',max(abs(trial[k]-active[k]) for k in trial))
assert max(abs(trial[k]-active[k]) for k in trial)<5
for tag,paths in [('Haunch',['Stock.tsv','Hash.tsv']),('HaunchTrial',['Proofs.tsv','District.tsv','Active.txt']),('HaunchSaved',['District.tsv','Active.txt'])]:
 for name in paths:shutil.copyfile(o/tag/name,dest/(tag+name))
for path in (o/'HaunchSaved').glob('*.jpg'):shutil.copyfile(path,dest/('Final'+path.name))
print('Before, after',sum(ref.values()),sum(active[k] for k in ref))

