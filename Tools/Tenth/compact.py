from pathlib import Path
from collections import Counter,defaultdict
import math
out=Path("Tools/Tenth/Output")
def read(file):return [l.split('\t')for l in(out/(file+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
s=read('Models')
gs=read('Groups')
def lods(r):return [(float(a.split('=')[0]),list(map(int,a.split('=')[1].split(','))))for a in r[-1].split('|')]
def pos(r):return tuple(map(float,r[2:5]))

# Use world-space distances at 90 degrees and bias 2. Limit the centre
# displacement and near transition spread in each spatial group.
import statistics
buckets=defaultdict(list)
allow={'Wick rush','Wet copper','Tidal ivory','Foundry bronze 0','Shell lime 0','Indigo','The Exchange','Chart brass','Salt oak 0','Passage enamel','Western silt','Drawn brass','Polished steps','Pale bank'}
for r in gs:
 l=lods(r)
 if len(l[-1][1])!=1 or len(l)>3:continue
 m=s[l[-1][1][0]]
 mat=Path(m[6]).stem
 if mat not in allow:continue
 if m[11:19]!=['Off','Off','False','2000','1','1','False','True']:continue
 if m[27] not in ('Transform,MeshFilter,MeshRenderer','Transform,MeshFilter,MeshRenderer,LODGroup'):continue
 if m[25]!='True' and mat not in ('Wet copper','Tidal ivory','Wick rush'):continue
 if any(s[i][17]=='True' or s[i][13]=='True' for _,ids in l for i in ids):continue
 if int(m[4])>6400:continue
 if mat=='Wick rush' and r[6] not in ('The wick fields','The Salt Harp'):continue
 if mat=='Tidal ivory' and r[6]!='White Forest shores':continue
 if mat=='Wet copper' and m[25]=='True':continue
 if any(q<=0 for q,ids in l[:-1]):continue
 reach=[float(r[5])/x for x,_ in l[:-1]]
 if not 4<reach[0]<5000:continue
 buckets[(r[6],m[6],*m[8:11],m[29],len(l))].append((pos(r),reach,r[0],int(m[4]),int(m[5]),float(r[5])))
def make():
 for key,bag in sorted(buckets.items()):
  plant=Path(key[1]).stem in ('Wet copper','Tidal ivory','Wick rush')
  bag.sort(key=lambda b:b[0],reverse=True)
  while bag:
   f=bag.pop();cs=[f];nv=f[3]
   for q in sorted(bag,key=lambda q:math.dist(q[0],f[0])+.6*abs(q[1][0]-f[1][0])):
    if nv+q[3]>28500 or len(cs)>=16:continue
    if any(max(a,b)>min(a,b)*(1.37 if plant else 1.38)for a,b in zip(q[1],f[1])):continue
    if math.dist(q[0],f[0])>min(175,(.34 if plant else .22)*min(q[1][0],f[1][0])):continue
    cand=cs+[q]
    center=tuple(map(statistics.mean,zip(*(x[0] for x in cand))))
    shift=[math.dist(x[0],center)for x in cand]
    if any(d>(.26 if plant else .16)*x[1][0] for x,d in zip(cand,shift)):continue
    if sum(x[3] for x in cand)>14000 and not plant:continue
    cs=cand;nv+=q[3];bag.remove(q)
   if len(cs)<2:continue
   center=tuple(map(statistics.mean,zip(*(x[0] for x in cs))))
   ds=[math.dist(x[0],center)for x in cs]
   reach=[statistics.median(x[1][k]for x in cs)for k in range(len(f[1]))]
   for j in range(len(reach)):
    reach[j]=max(reach[j],max(x[5]*.85+d+2 for x,d in zip(cs,ds)),max(x[1][j]for x in cs)*.90)
   if len(reach)>1 and reach[1]<reach[0]*1.08:continue
   yield key,cs,center,reach
packs=list(make())
for m in sorted(set(Path(k[1]).stem for k,_,_,_ in packs)):
 pl=[c for k,c,_,_ in packs if Path(k[1]).stem==m]
 print(m,len(pl),sum(map(len,pl)),sum(x[3] for c in pl for x in c))
print(len(packs),sum(len(c)for k,c,_,_ in packs),sum(x[3]for k,c,_,_ in packs for x in c))
(out/'Compact.tsv').write_text(''.join('\t'.join(map(str,[j,*center,','.join(map(str,reach)),','.join(x[2]for x in c),k[0],Path(k[1]).stem]))+'\n'for j,(k,c,center,reach) in enumerate(packs)),encoding='utf-8',newline='\n')
