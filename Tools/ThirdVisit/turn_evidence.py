from pathlib import Path
import shutil,numpy as np
O=Path(__file__).resolve().parent/'Output'
import csv
p=O/'TurnDeck'
def read(k):return list(csv.reader((p/(k+'.tsv')).open(),delimiter='\t'))

E=O.parent/'Evidence/TurnDeck'
E.mkdir(parents=True,exist_ok=True)
for f in p.iterdir():
 if f.suffix in ['.tsv','.jpg']:shutil.copyfile(f,E/f.name)
s=read('Shots')
assert len(s)==528
with (E/'Masks.tsv').open('w',encoding='utf-8',newline='') as out:
 w=csv.writer(out,delimiter='\t',lineterminator='\n')
 w.writerow(['level','path','shots','colour changes','expected pixels','uncovered','peak uncovered','affected views'])
 for i in range(4):
  for name in ['Across','Below','Climb']:
   a=[r for r in s if r[0][4]==str(i) and name in r[0]]
   assert len(a)==44 and all(int(r[11])>0 for r in a)
   line=[i,name,len(a),*[sum(int(r[k]) for r in a) for k in [7,11,12]],max(int(r[12]) for r in a),sum(int(r[12])>0 for r in a)]
   print(*line);w.writerow(line)
support=np.array([r[2:] for r in read('Support')],float)
assert support.shape==(52,4) and support[:,0].sum()==61152 and not np.any(support[:,1:3])

