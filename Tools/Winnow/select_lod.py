from pathlib import Path
from collections import Counter,defaultdict
import csv, math
out=Path("Tools/Winnow/Output")
data=list(csv.reader((out/'Stats.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
active=[a for a in data if a[8]=='True']
def cost(rows,field=0):
 d=Counter()
 for a in rows:d[a[field]]+=int(a[5])
 return d
def last(a):
 return a[7]=='alone' or int(a[7].split('/')[0])+1==int(a[7].split('/')[1])
far=[a for a in active if last(a)]
def tsv(name):return list(csv.reader((out/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
lookup={a[17]:a for a in active}
stock=tsv('Before/Stock')
byId={a[0]:lookup[a[-1]]for a in stock}
seen={name:[byId[v]for v in row.split(',')]for name,row in tsv('Before/Visible')}
levels=tsv("Levels")
groups=defaultdict(lambda:defaultdict(list))
owner={}
for row in levels:
 if row[1] in lookup:
  groups[row[0]][int(row[3])].append(lookup[row[1]])
  owner[row[1]]=row
def v(a,k=7):return tuple(map(float,a[k:k+3]))
views={row[0]:row for row in csv.reader(Path('Tools/Winnow/Views.tsv').read_text().splitlines(),delimiter='\t')}
def cen(a):return v(owner[a[17]])
def radius(a):return float(owner[a[17]][6])
def cutoff(a):return float(owner[a[17]][5])
def distance(a):return radius(a)/cutoff(a)/math.tan(math.radians(35))
def proposals(pitch=0.36,floor=160):
 todo={}
 for key,layers in groups.items():
  if not layers[0] or not layers[1] or len(layers[0])!=1 or len(layers[1])!=1:continue
  a,b=layers[0][0],layers[1][0]
  r=owner[a[17]]
  if r[11]!='True' or r[4]!='2' or r[10]!='None' or int(a[5])<900 or a[9]!=b[9]:continue
  if int(a[5])<int(b[5])*1.35 or float(owner[b[17]][5])!=0:continue
  size=radius(a); ran=distance(a)
  cut=min(size/(floor+size*.78),pitch,cutoff(a)*3.3)
  if cut<cutoff(a)*1.15:continue
  todo[key]=(a,b,r,cut)
 return todo
def delta(todo):
 count=Counter();c=Counter();used=Counter()
 for name,vis in seen.items():
  loc=v(views[name],1);fov=math.tan(math.radians(float(views[name][7])/2))
  for a in vis:
   if a[17] not in owner:continue
   r=owner[a[17]]
   if r[3]!='0' or r[0] not in todo:continue
   _,b,_,cut=todo[r[0]]
   if radius(a)/math.dist(loc,cen(a))/fov>cut:continue
   val=int(a[5])-int(b[5])
   count[name]+=val;c[a[0]]+=val;used[r[0]]+=1
 return count,c,used
if __name__=='__main__':
 x=proposals()
 n,c,used=delta(x)
 picks=[]
 for k in used:
  a,b,r,cut=x[k]
  if a[0] in ('Quay railway',) or r[12]!=owner[b[17]][12]:continue
  picks.append([r[13],a[17],b[17],r[5],f'{cut:.7f}',a[0],a[1],a[5],b[5],used[k],r[12]])
 with (out/'Candidates.tsv').open('w',encoding='utf8',newline='')as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(picks)
 print(len(picks),len({r[0] for r in picks}),sum(n.values())//31)
