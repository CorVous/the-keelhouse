from pathlib import Path
import csv,sys
import numpy as np
t=Path(__file__).resolve().parent
root=t/'Output'/sys.argv[1]
rows=list(csv.reader((root/'Probe.tsv').open(),delimiter='\t'))
def read(k):return np.fromfile(root/(k+'.rgb'),np.uint8).reshape(1080,1920,3)[::-1]
def counts(k):
 ref=read(k+'Original').astype('i2')
 stable=np.all(read(k+'Repeat')==ref,axis=2)
 for mode in dict.fromkeys(x[1] for x in rows):
  v=read(k+mode)
  difference=np.abs(v-ref).max(2)
  vals=difference[stable]
  yield [k,mode,int(stable.sum()),int(difference.max()),int(vals.max()),*(int((vals>p).sum()) for p in (0,2,4,8,16,32,64)),round(float(vals.mean()),5)]
records=[x for k in dict.fromkeys(z[0] for z in rows) for x in counts(k)]
with (root/'Difference.tsv').open('w',newline='') as f:
 w=csv.writer(f,delimiter='\t',lineterminator='\n');w.writerow('view mode stable max stableMax above0 above2 above4 above8 above16 above32 above64 mean'.split())
 w.writerows(records)
for row in records:print(*row)
if (root/'Folded.tsv').exists():
 r=list(csv.reader((root/'Folded.tsv').open(),delimiter='\t'))[1:]
 print(len(r),*[sum(int(x[i]) for x in r) for i in [1,2,3]])
