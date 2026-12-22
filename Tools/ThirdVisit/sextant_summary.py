"""Assess actual visible signal, masks, bounds and replay coverage. Use only recorded renders."""
from pathlib import Path
import re,shutil
from bundle_skyline import T,O,read,write
E=T/'Evidence/Bundlefef7dfc0'
def test(label):
 d=O/label
 msg=(O/(label+'.txt')).read_text(encoding='utf-8-sig')
 assert all(k in msg for k in ('same = True','restored = True','isDirty = False','reverted = 0','Count = 1370','built = 720,')),msg
 assert re.search(r'activeUndo = (\d+), afterUndo = \1\b',msg)
 rows=read(d/'Transitions.tsv')
 assert len(rows)==len(read(d/'SkylineViews.tsv'))==144
 expected={f'Q{zone}A{i}R{dist}' for zone,x in ((319,933),(9,912),(314,948),(317,873),(450,903)) for i in range(12) for dist in ([923,933,1019,1029] if zone==319 else [x,x+96])}
 assert {q['pose'] for q in rows}==expected
 assert all((d/(q['pose']+mode+'.jpg')).is_file() for q in rows for mode in ('Full','Reduced'))
 print(label,'redraw',max(int(q['redraw']) for q in rows),'selection',max(int(q['autoDifference']) for q in rows))
 return rows
def audit():
 first,second=[test(label) for label in ('SextantControl','Sextant')]
 keys='pose district bearing pitch fov range x y z'.split()
 assert [[q[k] for k in keys] for q in first]==[[q[k] for k in keys] for q in second]
 field=[]
 for label,table in (('SextantControl',first),('Sextant',second)):
  folder=O/label
  dst=E/label
  dst.mkdir(parents=True,exist_ok=True)
  for filename in ['Bounds.tsv','Skyline.tsv','Transitions.tsv','SkylineViews.tsv','Aspects.txt']:
   shutil.copyfile(folder/filename,dst/filename)
  shutil.copyfile(O/(label+'.txt'),dst/'Restore.txt')
  for zone in [319,9,314,317,450]:
   group=[r for r in table if int(r['district'])==zone]
   peak=max(group,key=lambda r:int(r['change']))
   name=peak['pose']
   for mode in ('Full','Reduced'):
    path=name+mode+'.jpg'
    shutil.copyfile(folder/path,dst/path)
   row=dict(test=label,district=zone,total=len(group),signalOver120=sum(int(q['fullSignal'])>120 for q in group),
       visible=sum(int(q['fullSignal'])>0 for q in group),blank=sum(int(q['fullSignal'])==0 and int(q['reducedSignal'])==0 for q in group),
       flags=sum(int(q['change'])>120 for q in group),maxChange=peak['change'],pose=name,
       maxRedraw=max(int(q['redraw']) for q in group),maxAuto=max(int(q['autoDifference']) for q in group))
   print(*row.values())
   field.append(row)
 write(E/'Visibility.tsv',field)
 assert all(not r[k] for r in field for k in ('maxRedraw','maxAuto','flags'))
if __name__=='__main__':
 if not __debug__:raise RuntimeError('Assertions required')
 audit()
