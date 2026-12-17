from pathlib import Path
from collections import Counter,defaultdict
import math
out=Path("Tools/Tenth/Output/Now")
def read(file):return [l.split('\t')for l in(out/(file+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
s=read('Models')
gs=read('Groups')
def lods(r):return [(float(a.split('=')[0]),list(map(int,a.split('=')[1].split(','))))for a in r[-1].split('|')]
def pos(r):return tuple(map(float,r[2:5]))

vs={r[0]:set(map(int,r[1].split(',')))for r in read('Visible')}
bound={int(i)for row in read("Levels") if row[-1] for _,ids in lods(row)for i in ids if i>=0}
members={i for g in gs for _,ii in lods(g) for i in ii}
far={lods(g)[-1][1][0] for g in gs}
def okay(r):return r[11:19]==['Off','Off','False','2000','1','1','False','True']and r[30]=='False' and r[32]=='True' and float(r[33])>0 and r[34:] == ['0','False']

import statistics
packs=defaultdict(list)
def add(group,i,center,steps):
 r=s[i]
 if not okay(r) or not r[7].startswith('Nightjar/') or r[31]!='True':return
 if not set(r[27].split(','))<=set('Transform MeshFilter MeshRenderer MeshCollider BoxCollider LODGroup'.split()):return
 if max(map(float,r[22:25]))>190 or int(r[4])>64000:return
 key=(len(steps),r[2],r[6],r[9],r[10],r[29])
 packs[key].append((center,steps,group,int(r[4]),i))
for g in gs:
 l=lods(g)
 if len(l[-1][1])!=1 or len(l)>3:continue
 if any(s[i][30]=='True' or s[i][17]=='True' for _,ids in l for i in ids):continue
 cuts=[float(g[5])/q for q,_ in l[:-1]]
 if min(cuts)<3 or max(cuts)>1650:continue
 add(g[0],l[-1][1][0],pos(g),cuts)
for i,r in enumerate(s):
 if i not in bound:add('-',i,tuple(map(float,r[19:22])),[])
def assemble():
 for key,bag in sorted(packs.items()):
  bag.sort(key=lambda t:t[0],reverse=True)
  while bag:
   f=bag.pop()
   c=[f];total=f[3]
   for q in sorted(bag,key=lambda q:math.dist(f[0],q[0])+.32*abs(sum(q[1])-sum(f[1]))):
    if total+q[3]>64000 or len(c)>=22:continue
    if any(max(a,b)>min(a,b)*1.72 for a,b in zip(q[1],f[1])):continue
    if math.dist(f[0],q[0])>min(260,.51*min(f[1]+q[1]+[800])):continue
    test=c+[q];ctr=tuple(map(statistics.mean,zip(*(x[0]for x in test))))
    if any(math.dist(x[0],ctr)>.35*min(x[1]+[550])for x in test):continue
    c=test;total+=q[3];bag.remove(q)
   if len(c)==1 and total<580:continue
   ctr=tuple(map(statistics.mean,zip(*(x[0]for x in c))))
   cuts=[max(statistics.median(x[1][j]for x in c),max(x[1][j]for x in c)*.83)for j in range(key[0])]
   extent=max(math.dist(ctr,tuple(map(float,s[x[4]][19:22])))+math.hypot(*map(float,s[x[4]][22:25]))for x in c)
   if cuts and extent>cuts[0]*.98 and len(c)>1:cuts[0]=extent*1.1
   if any(u>=v for u,v in zip(cuts,cuts[1:])):continue
   reach=max([540+extent,extent*3]+[j*1.31 for j in cuts])
   if reach>2250:continue
   yield [*ctr,','.join(map(str,cuts+[reach])),','.join(x[2]for x in c),','.join(str(x[4])for x in c),key[2]]
plan=list(assemble())
(out/'Distant.tsv').write_text(''.join('\t'.join(map(str,x))+'\n'for x in plan),encoding='utf8')
for n in ('Harp','Rain','Reef','Arc','West','Start','Bank'):
 rows=[[i for i in map(int,x[5].split(','))if i in vs[n]]for x in plan]
 print(n,len(vs[n]),sum(map(len,rows)),sum(bool(t)for t in rows),sum(int(s[i][5])for t in rows for i in t))
print(len(plan),sum(x[5].count(',')+1 for x in plan))
