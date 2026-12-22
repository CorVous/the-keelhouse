import sys, re, csv
import lettering as d
from pathlib import Path
folder=Path(__file__).parent/'Output'
with open(folder/'Scene.tsv',encoding='utf-8-sig') as f:
 rows=list(csv.reader(f,delimiter='\t'))
files={}
for a in rows:
 if not a[-1].endswith('.asset'):continue
 x,y,z=map(float,a[1][1:-1].split(','))
 files[a[-1]]=min(files.get(a[-1],1e9),x*x+y*y+z*z)
n=0
with (folder/'Signs.tsv').open('w',encoding='utf-8') as f:
 for path in sorted(files,key=files.get):
  for key,data in d.inv.bodies(path):
   n+=1
   try:rs=list(d.runs(d.scan(data)))
   except (ValueError,AssertionError,ZeroDivisionError,IndexError) as e:
    print('skip',path,key,type(e).__name__);continue
   for r in rs:
    if len(r)<4:continue
    if not any(r[0][1][3:]):continue
    a=d.read(r)
    if a and len(a[0])>1:print(path,key,a[0],a[1],sep='\t',file=f,flush=True)
print(n)
