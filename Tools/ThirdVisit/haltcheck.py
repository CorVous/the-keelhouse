from pathlib import Path
import csv,sys,shutil
from PIL import Image
import numpy as np
T=Path(__file__).resolve().parent
O=T/'Output'
H=O/'Halts'
A=O/'HaltTrial'
E=T/'Evidence'/'HaltRail'
saved=sys.argv[1]=='saved'
assert sys.argv[1] in ('trial','saved')
def rows(p):return list(csv.reader(p.open(),delimiter='\t'))
def delta(a,b):
 d=np.abs(a-b)
 return (round(float(d.mean()),4),int((d.max(2)>32).sum()))
stats=[]
for f in sorted(A.glob('Near*.jpg')):
 key=f.stem[4:]
 def frame(path,prefix):
  return np.array(Image.open(path/(prefix+key+'.jpg')),dtype=np.int16)
 a,b,c=[frame(A,x) for x in ['Near','Old','New']]
 pre=delta(a,b);post=delta(a,c)
 print(key,pre,post)
 assert post[0]<pre[0]*.45 and post[1]<pre[1]*.45
 stats.append([key,*pre,*post])
 if saved:stats[-1].extend(delta(frame(O/'HaltSaved','Near'),frame(O/'HaltSaved','New')))
assert len(stats)==9
p=rows(H/'Plan.tsv');o=rows(H/'Outline.tsv')
assert len(p)==12 and len(o)==48 and all(int(x[4])>int(x[5]) for x in o)
assert len(rows(A/'Mesh.tsv'))==12
assert [x[6] for x in p]==[x[6] for x in rows(A/'Mesh.tsv')]
print('triangles',sum(int(x[1]) for x in p),sum(int(x[2]) for x in p),'posts',sum(int(x[3]) for x in p))
if saved:
 for f in ['Mesh.tsv','Owners.tsv']:assert (A/f).read_bytes()==(O/'HaltSaved'/f).read_bytes()
 E.mkdir(exist_ok=True)
 for f in ['Scan.tsv','Sites.tsv','Plan.tsv','Outline.tsv']:shutil.copyfile(H/f,E/f)
 for f in ['Mesh.tsv','Owners.tsv']:shutil.copyfile(O/'HaltSaved'/f,E/f)
 for k in ('South20','Station44','North40'):
  for pref in ['Near','Old','New']:shutil.copyfile((A if pref=='Old' else O/'HaltSaved')/(pref+k+'.jpg'),E/(pref+k+'.jpg'))
 with (E/'Views.tsv').open('w',newline='') as f:
  csv.writer(f,delimiter='\t',lineterminator='\n').writerows([['pose','original_mae','original_over32','trial_mae','trial_over32','saved_mae','saved_over32'],*stats])
 assert all(x[5]<x[1]*.45 and x[6]<x[2]*.45 for x in stats)
else:(A/'Passed.txt').write_text('12 profiles, 48 outlines, nine views')

