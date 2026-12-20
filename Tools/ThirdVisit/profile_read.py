from pathlib import Path
import statistics as st,sys,collections,csv
lab=sys.argv[1]
D=Path('Tools/Visit/Output/bench/Output')/lab
E=Path('Tools/ThirdVisit/Evidence')/lab
E.mkdir(exist_ok=True)
a=collections.defaultdict(list)
for name,test,r,i,begin,drawn,end,delta,gc in csv.reader((D/'Samples.tsv').open(),delimiter='\t'):
 a[name,test,int(r)].append((int(i),float(begin),float(drawn),float(end),float(delta),int(gc)))
rows=[];totals=collections.defaultdict(list)
for k,m in a.items():
 v=[q[4] for q in m[3:]]
 t=[q[2]-q[1] for q in m[3:]]
 rows.append([*k,len(m),m[-1][3]/len(m),st.mean(v),st.median(v),st.median(t),max(v),m[0][-1]])
 totals[k[:2]].append(st.median(v))
with (E/'Trials.tsv').open('w',newline='') as f:
 wr=csv.writer(f,delimiter='\t');wr.writerow('View Mode Run N AllMean IntervalMean Median MedianDraw MaxInterval GC'.split());wr.writerows(rows)
for key,values in totals.items():print(*key,round(st.median(values),4),[round(v,3) for v in values])
if (D/'Views.tsv').exists():
 g=collections.defaultdict(lambda:[0,0,0])
 for name,obj,mesh,mat,shader,renderq,verts,tri,size,dist,batch,layer in csv.reader((D/'Views.tsv').open(),delimiter='\t'):
  x=g[name,shader];x[0]+=1;x[1]+=int(tri);x[2]+=int(verts)
 for name in dict.fromkeys(k[0] for k in g):
  sub=[(shader,*vals) for (view,shader),vals in g.items() if view==name]
  print(name,sum(r[1] for r in sub),sum(r[2] for r in sub))
  for line in sorted(sub,key=lambda q:-q[2])[:9]:print(*line)

