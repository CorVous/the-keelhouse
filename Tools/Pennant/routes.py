from pathlib import Path
R=Path("Tools/Pennant")
paths={}
for name,x,d in [('Ebb',487.5,-1),('Flood',572.5,1),('Neap',317.5,-1)]:
 paths[name]=[(x,149.054 if name=='Neap' else 150,2908),(x,150,2903),(x,150,2898),(x+d*.36,150,2896.3),(x+d*2,150,2894.5),(x+d*10,150,2894.5)]
paths["Head"]=[(788,150,2846),(779,150,2846),(776,150,2846.6),(774,150,2849),(774,150,2856)]
paths["Wind"]=[(255,157.29,2500),(258,157.21,2500),(261,157.23,2500),(263,157.19,2501),(264,156.82,2509)]
paths["Sill"]=[(293,148.12,-1510),(297.35,148.056,-1510),(300,148.058,-1510),(305,148.06,-1510),(313,148.04,-1510)]
paths["Door"]=[(290,620.85,95),(295.18,621.063,95),(296.94,621.096,94.812),(298.88,621.075,95),(300.08,620.55,95.6),(301.42,619.75,96.5),(302.7655,618.935,97.3905),(303.506,618.62,97.756),(304,618.28,98),(305.49,617.695,98.222),(306.855,617.276,98.11),(308,617,98),(310,617,98.25),(312,617,98.25)]
paths["Aisle"]=[(308.6,617,98.2),(310.6,617,98.35),(311.55,617,99.7),(311.75,617,104.6),(311.8,617,107),(312,617,108),(313,617,108.8)]
for name,x,z in [('Lower',271,-1100),('Upper',267,-520)]:
 p={}
 for row in (R/'Output/Ground.tsv').read_text().splitlines():
  a,b,c,f,n,j=row.split('\t')
  if float(a)==x and abs(float(b)-z)<=10 and float(b)%1==0 and f in ('11  Walking network','Salt kerbs and aprons') and float(n)>.9:p[float(b)]=max(float(c),p.get(float(b),0))
 paths[name]=[(x,y,b) for b,y in sorted(p.items())]
for name,x,z in [('Lower rail',271.5,-1100),('Upper rail',267.5,-520)]:
 lane=paths[name.split()[0]]
 paths[name]=[(x,y,b)for _,y,b in lane]
with (R/'Routes.tsv').open('w')as fp:
 for i,(label,p) in enumerate(paths.items()):
  for a,b in zip(p,p[1:]):print(i,label,'',*a,*b,sep='\t',file=fp)
