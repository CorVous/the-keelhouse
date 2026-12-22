"""Keep hidden cases separate and record the worst pixel from each viewpoint."""
from pathlib import Path
import csv,shutil
t=Path(__file__).resolve().parent
u=t/'Output'/'VeilEdges'
e=t/'Evidence'/'Drift'/'VeilEdges'
e.mkdir(exist_ok=True)
s=u.with_suffix('.txt').read_text(encoding='utf-8-sig')
assert all(k in s for k in ('same = True','isDirty = False','restored = True','reverted = 0','Count = 1370')) and s.split('activeUndo = ')[1].split(',')[0]==s.split('afterUndo = ')[1].split(',')[0]
(e/'Session.txt').write_text(s.rstrip()+'\n',encoding='utf8')
def read(name):
 shutil.copyfile(u/name,e/name)
 with (u/name).open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
views=read('Probes.tsv')
planes=read('Planes.tsv')
assert len(planes)==58 and len(views)==292
assert len(set((x['id'],x['case']) for x in views))==292
assert min(float(x['minSlack']) for x in planes)>0 and min(float(x['minFloor']) for x in planes)>.37 and all(x['planes']=='82' for x in planes)
out=[['pose','tries','mist_gt2','changed_views_gt2','changed_pixels_gt8','peak','redraw_peak']]
for name in ['Surface','Diver','Edge','High','Skim','West-11','West-5','All']:
 a=[x for x in views if x['case']==name or name=='All']
 if name!='All':assert len(a)==(1 if name.startswith('West') else 58)
 out.append([name,len(a),sum(int(x['visible2'])>0 for x in a),sum(int(x['gt2'])>0 for x in a),sum(int(x['gt8']) for x in a),max(int(x['change']) for x in a),max(int(x['redraw']) for x in a)])
 print(*out[-1])
with (e/'Poses.tsv').open('w',encoding='utf8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(out)
if (u/'Review.png').exists():shutil.copyfile(u/'Review.png',e/'Review.png')
if (u.parent/'VeilSave'/'Installed.tsv').exists():shutil.copyfile(u.parent/'VeilSave'/'Installed.tsv',e/'Installed.tsv')

