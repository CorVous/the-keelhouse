from pathlib import Path
from collections import Counter
folder=Path('Tools/Reachline/Output')
def rows(f):return [s.split('\t')for s in (folder/(f+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
def tally(stage):
 stock=rows(stage+'/Stock');visible={r[0]:[stock[int(i)]for i in r[1].split(',')]for r in rows(stage+'/Visible')}
 cost={k:(int(n),int(t))for k,n,t in rows(stage+'/Cost')}
 for k,sel in visible.items():
  assert cost[k]==(len(sel),sum(int(a[4])for a in sel))
 return stock,visible,cost
old,v0,c0=tally("Before")
new,v1,c1=tally("After")
def name(a):return tuple(a[1:10])
choices={int(r[0]):r for r in rows("SavedBuffers")}
def near(a):return int(a[2].split(' - ')[1])if a[2].startswith('Reachline - ')else None
assert Counter(name(a)for a in new if near(a)==None)==Counter(name(a)for a in old)
assert sorted(near(a)for a in new if near(a)!=None)==sorted(choices)
counts=Counter()
changes=[]
for k in v0:
 sel=v1[k]
 chosen=[near(a)for a in sel if near(a)!=None]
 assert Counter(name(a if near(a)==None else old[near(a)])for a in sel)==Counter(name(a)for a in v0[k]),k
 counts.update(chosen)
 cut=c0[k][1]-c1[k][1]
 assert cut==sum(int(choices[i][3])-int(choices[i][4])for i in chosen)
 changes.append((k,c0[k][1],c1[k][1],cut,len(chosen)))
assert len(changes)==40
print("Visible choices", counts)
total=sum(row[1]for row in changes)
saved=sum(row[3]for row in changes)
print(total,saved,round(saved/total*100,2),sum(1 for r in changes if r[3]>0),sorted(changes,key=lambda a:-a[3])[:5])
