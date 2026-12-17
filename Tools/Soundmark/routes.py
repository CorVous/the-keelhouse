from pathlib import Path
R=Path("Tools/Soundmark")
paths={}
r=(Path("Tools/Clearway/Routes.tsv")).read_text().splitlines()
for name,j in [("Dune",17298),("Fan",17262),("Five",17379)]:
 pts=[tuple(map(float,r[i].split('\t')[3:6]))for i in range(j,j+3)]
 pts.append(tuple(map(float,r[j+2].split('\t')[6:9])))
 paths[name]=pts
paths["Trees"]=[(1999,68.5,1389),(1999,68.5,1363)]
paths["Gauge"]=[(183,107.69,1745),(185.25,107.98,1745),(187.7,108.07,1745),(190,107.88,1745),(195,107.957,1745)]
paths["Voice"]=[(80,40,894.2),(86,40.01,894.2),(91,40.1,894.2),(97,40.116,894.2)]
paths["Splice"]=[(878,74.9,-2531),(884,74.97,-2531),(886.4,74.88,-2531),(891,74.86,-2531)]
paths["Reef"]=[(889,69.2,-2588),(896,69.2,-2588),(906,69.2,-2588)]
paths["Loom"]=[(1619,143.655,890),(1613,145.064,890),(1608.5,146.5,890),(1600,146.5,890)]
paths["Lace"]=[(67.6,2.065,169),(68.8,2.02,170.6),(70.02,2,171.585),(72.51,2,172.825),(74.645,2,174.415),(76,2,177)]
paths["High"]=[(166,9.58,159),(190,10.943,159)]
with (R/'Routes.tsv').open('w')as fp:
 for i,(label,p) in enumerate(paths.items()):
  for a,b in zip(p,p[1:]):print(i,label,'',*a,*b,sep='\t',file=fp)
