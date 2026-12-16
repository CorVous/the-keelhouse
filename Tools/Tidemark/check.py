from motion import *
from collections import Counter
def qa(phase):
 cases=list(runs(phase))
 print(phase,len(cases),'failed',sum(bool(r[-1])for r in cases))
 worst={}
 for name,h,s,p,err in cases:
  if err:worst.setdefault(name.split()[0],(1000,name,s,err));continue
  v,i=max(stats(p));k=name.split()[0]
  worst[k]=max(worst.get(k,(0,)),(round(v,2),name,s,' '.join(str(round(x,3))for x in p[i][:3])))
 for r in sorted(worst.values(),reverse=True)[:17]:print(*r)
if __name__=='__main__':
 for p in sys.argv[1:]:qa(p)
