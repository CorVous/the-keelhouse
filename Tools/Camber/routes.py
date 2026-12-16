from common import *
cams={0:'South',1:'Draw',2:'Soundings',3:'Break',5:'North',13:'Archive',16:'Fruit',18:'Landing',20:'Apron',22:'Dry',31:'Elbow',33:'Freshwater',34:'Bough',41:'Shaft',43:'Fourth'}
def routes():
 with (D/'Lanes.tsv').open('w') as out,(D/'Views.tsv').open('w')as shots:
  for i in range(0,180,10):
   for j,a,b,A,B,C,E,d,g,h in patches(i):
    m=(A+B)*.5
    k=(B-A).unit()
    if j==32:continue
    if j==31:
     d=V(.78,0,-.625).unit();k=d.cross(Y);g=0;h=.012
     m=V(-271.98,60.088,-1110)
    for lane in [-1,0,1]:
     radius=.50 if j==31 else (2.35 if i==130 else .58 if i>=100 and i<=160 else 1.18)
     start=m+k*(radius*lane)
     # Uniform horizontal sample length in both directions
     points=[start+d*t+Y*(t*(g if t<0 else h))for t in [-1.44,0,1.44]]
     if j==31:
      points=[start+Z*1.44,start,start+X*1.44+Y*.019]
     print(f'{j:02d}/{lane}',' '.join(pp(p)for p in points),sep='\t',file=out)
    if j in cams:
     v=d*(-1 if g>0 else 1)
     p=m+v*2.34+Y*1.32+k*.27
     print(cams[j],*p,*(m+d*.1),61,sep='\t',file=shots)
routes()
with (D/'Lanes.tsv').open('a') as out,(D/'Views.tsv').open('a')as shots:
 for i in range(2):
  m=V(-269.65-i*10,60.088+i*4.25,-1110)
  for j in [-1,0,1]:
   points=[m+Z*(.43*j)+X*x for x in (-1.44,0,1.44)]
   print(f'{48+i}/{j}',' '.join(pp(p)for p in points),sep='\t',file=out)
  print(f'Sill{i}',*(m+X*1.31+Y*.61),*m,52,sep='\t',file=shots)
with (D/'Lanes.tsv').open('a') as out,(D/'Views.tsv').open('a')as shots:
 for n,(x,y,z)in enumerate([(255.097,137.206,-1548),(203.88,329.458,-876),(187.99,364.59,-750),(220.49,461.759,-414)]):
  m=V(x,y,z)
  for j in [-1,0,1]:
   points=[m+Z*(1.28*j)+X*x for x in (-1.44,0,1.44)]
   print(f'{50+n}/{j}',' '.join(pp(p)for p in points),sep='\t',file=out)
  print(f'Cross{n+1}',*(m-X*2.08+Y*1.26),*m,68,sep='\t',file=shots)
