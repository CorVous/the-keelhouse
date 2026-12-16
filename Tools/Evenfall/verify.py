from pathlib import Path
import csv,struct,statistics,collections
out=Path("Tools/Evenfall/Output")
def report(phase):
 rows=list(csv.reader((out/(phase+".tsv")).read_text(encoding="utf-8-sig").splitlines(),delimiter="\t"))
 def cast(name):
  return list(struct.iter_unpack("ff",(out/(name+".bin")).read_bytes()))
 a=cast("PreviewBefore")
 b=cast(phase+"After")
 assert len(a)==len(b)==33*int(rows[-1][8])
 print('objects',len(rows),'sections',len(a)//99,'probes',len(a),'new triangles',sum(int(r[6])-int(r[5])for r in rows))
 for j in [0,1]:
  for vals in (a,b):
   ss=sorted(abs(v[j])for v in vals)
   print(['own','scene'][j],['before','after'][vals is b],'p50,95,99,max in mm',*[round(ss[int(x*(len(ss)-1))]*1000,3)for x in [.5,.95,.99,1]],'missing',ss.count(1.0))
 problems=[]
 for r in rows:
  i,k=map(lambda s:int(s)*33,r[7:9])
  pre=[abs(t[0])for t in a[i:k]]
  post=[abs(t[0])for t in b[i:k]]
  g=sum(abs(t[1])>.02 and abs(q[1])<.01 for t,q in zip(b[i:k],a[i:k]))
  if max(post)>.004 or g:problems.append((r[1],max(pre),max(post),g))
 print('outliers',len(problems),problems[:12])
 return a,b,rows
if __name__=='__main__':
 a,b,rows=report('Saved')
 assert len(a)==123552 and len(rows)==81
 assert max(abs(v[0])for v in b)<.007
 assert len([v for v in b if abs(v[1])<.001])>=.99*len(b)
 assert not any(abs(t[1])>.02 and abs(q[1])<.01 for t,q in zip(b,a))
