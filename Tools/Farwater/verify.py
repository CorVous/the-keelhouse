from pathlib import Path
from statistics import median
root=Path(__file__).resolve().parent
d=root/'Output'
def rows(f):
 return [line.split('\t') for line in (d/(f+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
def visible(folder):
 return {key:set(map(int,v.split(','))) for key,v in rows(folder+'/Visible')}
s=rows('Before/Stock')
t=rows('After/Stock')
assert len(s)==len(t) and len(set(r[-1]for r in s))==len(s)
assert all(r[:20]==z[:20] and r[-1]==z[-1] for r,z in zip(s,t))
assert all((r[21]!=z[21])==(r[16]=='Pale bank')for r,z in zip(s,t))
a=visible('Before')
b=visible('After')
assert a.keys()==b.keys()
chosen={row.split('\t')[0] for row in (root/'Selected.tsv').read_text().splitlines()}
owner={}
for record in rows('Before/Levels'):
 if record[0] in chosen:
  for level in record[9].split('|'):
   for idx in map(int,level.split('=')[1].split(',')):
    assert idx>=0 and idx not in owner
    owner[idx]=record[0]
def norm(seen):
 return {owner.get(i,i) for i in seen}
def cost(seen):
 return sum(int(s[i][4]) for i in seen)
report=[]
for key,x in a.items():
 y=b[key]
 assert (x^y)<=owner.keys(),key
 assert norm(x)==norm(y),(key,len(norm(x)-norm(y)),len(norm(y)-norm(x)))
 assert cost(y)<=cost(x),key
 report.append((key,len(x),len(y),cost(x),cost(y),cost(x)-cost(y),round((1-cost(y)/cost(x))*100,2)))
print(*report,sep='\n')
print('Sums',sum(r[3]for r in report),sum(r[4]for r in report))
samples={}
for name,j,k,time in rows('Matched/Timing'):
 if int(j)>=0:samples.setdefault(name,[[],[]])[int(k)].append(float(time))
ratios=[];times=[]
for name,(x,y) in samples.items():
 assert len(x)==len(y)==24
 diff=[100*(1-b/a) for a,b in zip(x,y)]
 ratios.extend(diff)
 times.append((name,round(median(x),3),round(median(y),3),round(median(diff),2),sum(r>0 for r in diff)))
print('Paired',len(ratios),median(ratios),sum(r>0 for r in ratios))
for path,labels,values in [('Counts','View BeforeRenderers AfterRenderers BeforeTriangles AfterTriangles Saved Percent',report),('Times','View BeforeMs AfterMs PairedPercent FasterOf24',times),('Pixels','View Above12 Above48 Peak Sum',rows('Matched/Pixels'))]:
 (root/(path+'.tsv')).write_text('\n'.join('\t'.join(map(str,r)) for r in [labels.split()]+values)+'\n',newline='\n')
