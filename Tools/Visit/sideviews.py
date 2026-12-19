"""Use a different shoulder, stature and distance for the second walk."""
from pathlib import Path
import numpy as np,csv
p=Path(__file__).parent
rs=[r for r in csv.DictReader(open(p/'Sites.tsv',encoding='utf8'),delimiter='\t') if r['group'].endswith('Life')]
with open(p/'Output'/'shoulder.tsv','w') as f:
 for i in range(0,len(rs),7):
  r=rs[i]
  a,b=np.array([float(r[k+s])for k in ['eye','target'] for s in 'XYZ']).reshape(2,3)
  d=a-b;side=np.cross(d,[0,1,0]);side/=np.linalg.norm(side)
  eye=a+side*.49*(-1 if i%2 else 1)+d*[.15,0,.15]+[0,.17 if i%3 else -.22,0]
  print('Shoulder'+r['id'],*eye,*b,63,sep='\t',file=f)

