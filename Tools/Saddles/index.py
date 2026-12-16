from hull import *
def supports(i):
 v,t=raw(i)
 y=min(q[1] for q in v)if i!=254 else -6.
 groups=clusters(i,lambda p:abs(p[1]-y)<.002)
 sites=[]
 for g in sorted(groups,key=len,reverse=True):
  avg=V(*(sum(k)/len(g)for k in zip(*g)))
  p=centre(g)if len(g)>30 else V(*min(g,key=lambda q:dist(q,avg)))
  if any(dist(p,a)<.05 for a,r in sites):continue
  r=max(dist(p,a)for a in g)
  if i>=386 and i<=392:r=7.07
  sites.append((p,r))
 return sites
def roster():
 result=[]
 for i in [20,23,26,29,32]+sorted(int(q.stem)for q in D.glob('*.raw')if q.stem.isdigit()and int(q.stem)>100):
  for j,(p,r)in enumerate(supports(i)):
   result.append((i,j,*p,r,bed(p)))
 return result
def out(k,a):
 (D/(k+'.tsv')).write_text(''.join('\t'.join(map(str,row))+'\n'for row in a))
if __name__=='__main__':
 rows=roster()
 out('Caps',rows)
 print(len(rows),Counter(round(bed(V(x,y,z))>y-.1)for i,j,x,y,z,r,b in rows))
 for i in [14,35]:
  g=clusters(i,lambda p:p[1]<(-2.99 if i==14 else -3.799))
  a=[p for p in g if 40<centre(p)[0]<83 and -48<centre(p)[2]<35]
  print(i,len(a),Counter(map(len,a)),[tuple(round(t,1)for t in centre(p))for p in a[:9]])
