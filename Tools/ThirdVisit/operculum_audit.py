from pathlib import Path
import csv,sys,re,shutil
t=Path(__file__).resolve().parent
o=t/'Output'
base=t/'Evidence/Operculum'
def rows(p):
 with p.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
def check(run,folder):
 d=o/run;e=base/folder;e.mkdir(exist_ok=True)
 p=o/(run+'.txt')
 s=p.read_text(encoding='utf-8-sig')
 assert all(x in s for x in ('same = True','isDirty = False','restored = True','reverted = 0','Count = 1370'))
 assert re.search(r'activeUndo = (\d+), afterUndo = \1\b',s)
 shutil.copyfile(p,e/p.name)
 for p in d.iterdir():
  if p.name in ('Boundary.tsv','Course.tsv','Fit.txt','Skyline.tsv','Appearance.tsv','Lag.tsv') or p.suffix=='.jpg' and p.stem.startswith(('LowWideWalk1B108','Return0','Return25','Return49','B1H0','B1H4','B1H10','A43','A44')):
   shutil.copyfile(p,e/p.name)
 return d
gd=check('OperculumGate','Gate')
assert len(rows(gd/'Boundary.tsv'))==54
course=rows(gd/'Course.tsv')
assert len(course)==124
print('affected through exit',[x['key'] for x in course if float(x['fromAnchor'])<=1324 and int(x['exposed']) and x['priorFull']=='False'])
saved='installed' in sys.argv
d=check('OperculumInstalled' if saved else 'OperculumProof','Installed' if saved else 'Preview')
old=(gd/'Skyline.tsv').read_text(encoding='utf-8-sig').splitlines()
new=(d/'Skyline.tsv').read_text(encoding='utf-8-sig').splitlines()
assert old==new[:-1] and new[-1].split('\t')[:6]==['34','1','1300','1324','52800','8950']
lag=rows(d/'Lag.tsv')
assert len(lag)==16 and all(x['wanted']==x['full'] for x in lag)
print('slowest slot',max(int(x['updates']) for x in lag))
a=rows(d/'Appearance.tsv')
b=[x for x in a if x['pose'].startswith('B')]
r=[x for x in a if not x['pose'].startswith('B')]
assert len(a)==len(set(x['pose'] for x in a))==151 and len(b)==96 and len(r)==55
assert all(int(x['control'])==0 for x in a)
assert all(x['guard']=='True' and int(x['autoFull'])==0 for x in r)
for x in b:
 incoming=x['pose'].endswith('In')
 assert incoming==(x['guard']=='True')
 assert int(x['autoFull' if incoming else 'autoFar'])==0,x
print('approach visible',sum(int(x['fullVisible'])>120 for x in r),'positive',max(int(x['fullFar']) for x in r))
print('orbit visible',sum(int(x['fullVisible'])>120 for x in b),'max',max((int(x['fullFar']),x['pose']) for x in b))
print('orbit flags',[(x['pose'],x['fullFar']) for x in b if int(x['fullFar'])>120])
if saved:
 before=rows(o/'OperculumProof/Appearance.tsv')
 assert [x['pose'] for x in before]==[x['pose'] for x in a]
 print('largest drift',max(abs(int(x['fullFar'])-int(y['fullFar'])) for x,y in zip(before,a)))
