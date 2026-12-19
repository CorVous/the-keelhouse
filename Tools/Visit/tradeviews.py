from trades import stages
from pathlib import Path
import numpy as np
here=Path(__file__).parent
o=here/'Output'
with open(o/'trades.tsv','w') as f:
 for row in (o/'camera.tsv').read_text().splitlines():
  id,*q=row.split('\t')
  if not id.startswith('Visit') or int(id[-3:]) not in stages:continue
  n=id[-3:]
  r=np.array(q,float);aim=r[3:6]+np.array([0,.045,0])
  old=o/'POST'/(id+'.jpg')
  backup=o/'POST'/('Previous'+n+'.jpg')
  if not backup.exists():backup.write_bytes(old.read_bytes())
  print(row,file=f)
  if n=='107':aim[1]+=.228
  d=r[:3]-aim
  d[1]=0
  d/=np.linalg.norm(d)
  eye=aim+(.91 if n=='107' else .54)*d+np.array([.24*d[2],.18,-.24*d[0]])
  if n in ['169','120']:eye=aim+np.array([.035,.26,.67])
  print('Craft'+n,*eye,*aim,42,sep='\t',file=f)


