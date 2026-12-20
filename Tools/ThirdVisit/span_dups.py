from pathlib import Path
import csv, sys, collections
import numpy as np
t=Path(__file__).resolve().parent
o=t/'Output'/'SpanScan'
def readfile(phase):
 rows=[r for r in csv.reader((o/'Sources.tsv').open(encoding='utf-8-sig'),delimiter='\t') if r[0]==phase]
 p=np.memmap(o/(phase+'.bin'),mode='r',dtype='<f4').reshape(-1,3,3)
 c=np.memmap(o/(phase+'.data'),mode='r',dtype=[('n','<3f4'),('c','<u4')]).reshape(-1,3)
 assert len(p)==len(c)==sum(int(r[2]) for r in rows)
 return rows,p,c
def audit(phase):
 rows,p,c=readfile(phase)
 a=p.copy()
 a[a==0]=0
 _,ids=np.unique(a.reshape(-1,3).view('V12'),return_inverse=True)
 v=ids.reshape(-1,3);order=np.argsort(v,axis=1)
 keys=np.take_along_axis(v,order,axis=1).view('V24').ravel()
 ix=np.argsort(keys,kind='stable')
 ok=np.nonzero(keys[ix[:-1]]==keys[ix[1:]])[0]
 owner=np.repeat(np.arange(len(rows)),[int(r[2]) for r in rows])
 reports=collections.Counter()
 with (o/(phase+'Dup.tsv')).open('w',newline='') as f:
  w=csv.writer(f,delimiter='\t',lineterminator='\n')
  w.writerow('first second i j orientation data area x y z'.split())
  for u in ok:
   i,j=ix[u],ix[u+1]
   r=rows[owner[i]];s=rows[owner[j]]
   n=np.cross(p[[i,j],1]-p[[i,j],0],p[[i,j],2]-p[[i,j],0])
   d=float(n[0]@n[1]);ori='opposite' if d<0 else 'same' if d>0 else 'flat'
   x,y=c[i,order[i]],c[j,order[j]]
   shade='color' if (x['c']!=y['c']).any() else 'normal' if (x['n']!=y['n']).any() else 'identical'
   reports[r[3],s[3],ori,shade]+=1
   w.writerow([r[3],s[3],i-int(r[1]),j-int(s[1]),ori,shade,round(float(np.linalg.norm(n[0])*.5),6),*p[i].mean(axis=0)])
 print(phase,len(rows),len(p),len(ok),reports.most_common(14))
if __name__=='__main__':
 for phase in ['Source','Built']:audit(phase)

