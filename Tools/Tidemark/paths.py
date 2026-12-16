from frame import *
paths=[]
def route(name,pts):
 a=[pts[0]]
 for p,q in zip(pts,pts[1:]):
  L=math.dist(flat(p),flat(q));count=max(1,round(L/.040))
  for j in range(1,count+1):a.append(p+(q-p)*(j/count))
 paths.append((name," ".join(",".join(f"{x:.6f}"for x in p)for p in a)))
def walk(n,k):
 start=edge(n,k)[0];a=crest(n);e=mount(n)+10.6
 z=start-(1.11 if n in road else 1.44)
 return [floor(n,x,k) for x in [z,start,(start+a)/2,a,a+.15,a+.32,a+.47,a+.62,e-.62,e-.47,e-.32,e-.15,e-.08]]
for n in ids:
 num=(n-215)//3+1
 for k in [-.61,-.315,0,.315,.61]:route(f'Exit{num:02} {k}',walk(n,k))
 for k in [-.70,0,.70]:
  def along(q):
   x=(edge(n,0)[0]-1.52+k if n in road else -.51+k)
   if n in road:x+=q*(edge(n,.8)[0]-edge(n,-.8)[0])/1.6
   return floor(n,x,q)
  route(f'Deck{num:02} {k}',[along(q)for q in [-2.22,-1.21,0,1.21,2.22]])
 for s in [-1,1]:
  pts=walk(n,0)
  start=-.56 if n in deck else edge(n,0)[0]-1.44
  route(f'Turn{num:02} {s}',[floor(n,start,s*1.63),floor(n,start+.12,s*.82),floor(n,start+.36,s*.27)]+pts[1:])
tsv('Lanes',paths)
print(len(paths)*4)
