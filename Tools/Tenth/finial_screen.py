from pathlib import Path
from collections import Counter
root=Path("Tools/Tenth")
def read(name):return [l.split('\t')for l in (root/'Output'/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
changes={}
for i,name,b,a,adjust,raw,after,mat in read('ShoalGroups'):
 for j,(f,g) in enumerate(zip(map(float,raw.split(',')),map(float,after.split(',')))):
  if f>0 and float(adjust)*f/(float(a)*g)<.999:changes[i,j]=mat
print(len(changes),Counter(changes.values()).most_common(10))
from collections import defaultdict
test=defaultdict(list)
for i,j,n,old,cut,small,big,hi,lo,rgb,edge,name,mat in read("ShoalReview"):
 test[i,int(j)].append(tuple(map(int,[small,big,hi,lo,rgb,edge])))
assert set(test)==set(changes) and all(len(t)==5 for t in test.values())
bounds={r[0]:float(r[2]) for r in read('ShoalGroups')}
cuts={(r[0],int(r[1])):float(r[4])for r in read('ShoalReview')}
def accept(rows):
 if min(max(x[2] for x in rows),max(x[3] for x in rows))<10:return False
 for a,b,h,l,r,e in rows:
  if a>950 or b>168 or r>34000 or e>360:return False
  if abs(h-l)>max(23,.23*max(h,l)) or e>max(47,.64*max(h,l)):return False
 return True
ok={k for k,v in test.items()if accept(v) and bounds[k[0]]<=.55*cuts[k]}
print(len(ok),len(set(i for i,j in ok)),Counter(changes[k]for k in ok).most_common(18))

(root/'Output'/'FinialRules.tsv').write_text(''.join(f'{i}\t{j}\n' for i,j in sorted(ok)),newline='\n')

assert len(ok)==339
import sys
if '--check' in sys.argv:
 allowed=ok
 plan=read("FinialGroups")
 wide={t[0]:t for t in read("ShoalGroups")}
 changed=set()
 for i,name,b,a,adjust,raw,after,mat in plan:
  initial=list(map(float,raw.split(',')))
  adjusted=list(map(float,after.split(',')))
  wsize=float(wide[i][4])
  candidates=list(map(float,wide[i][6].split(',')))
  for j,(f,g)in enumerate(zip(initial[:-1],adjusted[:-1])):
   rel=float(adjust)*f/(float(a)*g)
   testRange=wsize*f/(float(a)*candidates[j])
   if abs(rel-1)<.00001:continue
   assert rel>=testRange-.00001 and rel<1.0 and (i,j)in allowed
   changed.add((i,j))
 print(len(plan),len(changed),'versus',len(allowed),'changed size',sum(r[3]!=r[4]for r in plan))
 print('range scaling',sum(1 for a in plan if a[1].startswith("Long view ")))
 print('tweaked',len(allowed-changed))
 assert changed==ok and len(plan)==268
