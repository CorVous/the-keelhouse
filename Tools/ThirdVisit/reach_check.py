from pathlib import Path
import csv, shutil
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence'/'Reach'
def data(tag,table):
 return list(csv.reader((o/tag/table).open(encoding='utf-8-sig'),delimiter='\t'))
def take(tag,*files):
 fold=e/tag;fold.mkdir(exist_ok=True,parents=True)
 for file in files:shutil.copyfile(o/tag/file,fold/file)
a,b,c='ReachBanks','ReachTrial','ReachAfter'
base=data(a,'Walk.tsv')
assert len(base)==36
assert data('ReachPort','Walk.tsv')==base[:12]
for tag in (a,b,'ReachSave',c):
 assert data(tag,'Walk.tsv')==base
 assert data(tag,'Floor.tsv')==data(a,'Floor.tsv')
 assert not data(tag,'Snags.tsv') and not data(tag,'Joints.tsv')
for x in base:
 assert int(x[4])==int(x[5])==0 and float(x[6])<=.0045 and float(x[7])<=.037
print('trips',len(base),'moves',sum(int(x[3]) for x in base),'worst step',max(float(x[7]) for x in base),'max drift',max(float(x[6]) for x in base))
assert len(data(b,'Footings.tsv'))==7 and max(abs(float(x[-1])) for x in data(b,'Footings.tsv'))<.0001
assert [x[5] for x in data(b,'Marks.tsv')]==['(-1.00, 0.00, 0.00)','(0.00, 0.00, 1.00)','(0.00, 0.00, 1.00)','(0.00, 0.00, 1.00)','(-1.00, 0.00, 0.00)','(0.00, 0.00, -1.00)','(0.00, 0.00, 0.00)','(0.00, 0.00, 0.00)']
old=data(b,'Checks.tsv');new=data(c,'Checks.tsv')
assert len(old)==len(new)==6
for x,y in zip(old,new):
 assert x[:3]==y[:3] and x[4]==y[3] and x[6]==y[4] and y[5]=='0'
print('added triangles',sum(int(x[6])-int(x[5]) for x in old))
take('Reach','Lifts.tsv','Fittings.tsv')
take('ReachPort','Walk.tsv')
for tag in (a,c):
 take(tag,'Floor.tsv','Walk.tsv','Views.tsv',*[p.name for p in (o/tag).glob('*.jpg')])
take(b,'Marks.tsv','Checks.tsv','Footings.tsv','Walk.tsv')
take(c,'Checks.tsv')

