"""Compare two post-callback courses, including all newly exposed flags."""
from loom_report import *
p=load('Walk',['Mask','Moves','Cuts','Pool','Eyes'])
old=t/'Output'/'SillWalk'
for k in ['Eyes','Pool','Mask','Moves','Cuts']:
 a,b=[read(folder/(k+'.tsv')) for folder in (old,p)]
 if k=='Eyes': assert a==b
 if k=='Pool':
  assert len(a)==len(b)==4124
  assert [r[:3] for r in a]==[r[:3] for r in b]
  moved=[[u[0],u[3],v[3],u[4],v[4]] for u,v in zip(a,b) if u!=v]
  print('Changed bounds or thresholds',len(moved))
  save(e/'Course'/'Bounds.tsv',[['group','before_center','after_center','before_cuts','after_cuts'],*moved])
 if k=='Mask':
  assert len(a)==len(b)==241
  assert [r[:3] for r in a]==[r[:3] for r in b]
  diff=collections.Counter(u[0] for u,v in zip(a,b) if u[6:]!=v[6:])
  print('Other isolated differences',diff)
  assert set(map(int,diff))<=set(range(3101,3110))
 if k=='Moves':
  assert len(a)==len(b)==850
  results=[]
  for x,y in zip(a,b):
   assert x[0]==y[0] and x[2]==y[2]=='0'
   u,v=int(x[1]),int(y[1])
   results.append([x[0],u,v,v-u,int(u>120),int(v>120)])
  print('Total changes and flags',[(sum(r[k] for r in results),sum(r[k]>120 for r in results),max(r[k] for r in results)) for k in (1,2)])
  print('Improved unchanged worse',sum(r[3]<0 for r in results),sum(r[3]==0 for r in results),sum(r[3]>0 for r in results))
  print('New flags',[r[:4] for r in results if r[4]<r[5]])
  print('Worst changes',sorted(results,key=lambda r:-r[3])[:4])
  header=['step','before','after','delta','before_flag','after_flag']
  save(e/'Course'/'FullRoute.tsv',[header,*results])
  save(e/'Course'/'Review.tsv',[header,*sorted((r for r in results if r[4] or r[5]),key=lambda r:-r[2])])
 if k=='Cuts':
  assert 'built = '+str(3918+sum(int(r[-1])>=0 for r in b))+',' in (p/'Run.txt').read_text()
  print('Changed triggers',len({tuple(r[:4]) for r in a}^{tuple(r[:4]) for r in b}))
for key in ('RYera14','WCloth77','RCloth6','RCloth13','WShore72','WCloth48','WCloth51'):
 for side in ('Prior','Auto'):
  for tag,folder in [('Original',old),('Updated',p)]:
   name=key+side+'.jpg'
   shutil.copyfile((folder if tag=='Original' else t/'Output'/'LoomWalk')/name,e/'Course'/(tag+name))
for key in ('WStair38','WYera13'):
 for side in ('Prior','Auto'):
  name=key+side+'.jpg'
  shutil.copyfile(t/'Output'/'LoomWalk'/name,e/'Course'/('Updated'+name))

