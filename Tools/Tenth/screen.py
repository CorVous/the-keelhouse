from pathlib import Path
from collections import defaultdict
root=Path("Tools/Tenth")
def trial(name):return [l.split('\t')for l in (root/'Output'/name).read_text(encoding='utf-8-sig').splitlines()]
test=defaultdict(list)
for i,j,angle,old,cut,n12,n48,hi,lo,change,name,mat in trial("ShelfReview.tsv"):
 test[i,int(j)].append((int(n12),int(n48),int(hi),int(lo),int(change),name,mat))
assert len(test)==926 and all(len(v)==3 for v in test.values())
def scores(v):
 return (max(r[0]for r in v),max(r[1]for r in v),max(abs(r[3]-r[2])for r in v),max(r[4]for r in v),max(r[2]for r in v))
def ok(v):
 a,b,d,amount,area=scores(v)
 if area<8 or max(row[3]for row in v)<5:return False
 return a<=1150 and b<=235 and d<=430 and amount<=43000 and all(abs(hi-lo)<max(35,.34*max(hi,lo)) for _,_,hi,lo,*_ in v)
allowed={k for k,v in test.items()if ok(v)}
assert len(allowed)==533
(root/'Output'/'MeasuredRules.tsv').write_text(''.join(f'{i}\t{j}\n'for i,j in sorted(allowed)),newline='\n')
print(len(allowed),'steps of',len(test),'accepted in',len(set(i for i,_ in allowed)),'groups')
if '--check' in __import__('sys').argv:
 plan=trial("MeasuredGroups.tsv")
 wide={t[0]:t for t in trial("ShelfGroups.tsv")}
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
 assert len(plan)==426 and allowed==changed
