from compare import *
from trades import stages
ids=[r['id'] for r in v if r['group'].endswith("Life")]
keys=[r['id'] for r in v if r['group']=='Visit' and int(r['id'][-3:]) in stages]
results=[]
for label in ids+keys:
 a=np.asarray(img(label if label in ids else 'Previous'+label[-3:],'PRE' if label in ids else 'POST'),float)
 b=np.asarray(img(label,'POST'),float)
 delta=np.max(abs(a-b),axis=-1)
 results.append([label,int((delta>21).sum()),int((delta[90:198,173:339]>21).sum()),round(float(b.mean()),1)])
with open(here/'Evidence'/'Changes.tsv','w',encoding='utf8',newline='') as f:
 w=csv.writer(f,delimiter='\t',lineterminator='\n')
 w.writerow('site changed centre luminance'.split());w.writerows(results)
print(len(results),'comparisons',sum(r[1]<40 for r in results),'low change',sum(r[2]<10 for r in results),'low central change')
print(sorted(results,key=lambda r:r[1])[:9])
sheets(ids,7,162,56,'life')
sheets(['Craft'+str(i).zfill(3) for i in stages],7,197,21,'objects')


tour='EndsLife002 EndsLife014 HeightLife086 ShoreLife001 HeightLife093 HeightLife100 LinesLife006 LinesLife027 LinesLife043 ShoreLife029 Visit079 Visit068'.split()
sheets(tour,2,320,12,'tour',True,{k:'Previous'+k[-3:] for k in keys})
