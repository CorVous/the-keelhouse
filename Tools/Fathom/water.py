from pathlib import Path
import csv,sys,math
d=Path('Tools/Fathom/Output')
def verify(tag):
 t=list(csv.reader((d/f'Faces{tag}.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
 flat=[];seam=[]
 for name,*row in t:
  pts=[tuple(float(n)for n in row[i:i+3])for i in (0,3,6)]
  x,y,z=zip(*pts)
  assert min(x)>=53-1e-5 and max(x)<=67+1e-5 and min(z)>=-76-1e-5 and max(z)<=-66+1e-5
  if max(y)-min(y)>.00001:
   assert max(abs(u-62) for u in x)<1e-5
   assert abs(min(y)+.608)<1e-5 and abs(max(y)+.41)<1e-5
   seam.append((max(y)-min(y))*(max(z)-min(z))*.5)
   continue
  if name=='Swim basin 0':
   assert min(x)>=62-1e-5 and abs(y[0]+.41)<1e-5
  else:
   assert max(x)<=62+1e-5 and abs(y[0]+.608)<1e-5
  area=((z[1]-z[0])*(x[2]-x[0])-(z[2]-z[0])*(x[1]-x[0]))/2
  assert area>0
  flat.append((x,y,z,area))
 assert abs(sum(r[3]for r in flat)-140)<1e-4 and abs(sum(seam)-1.98)<.0001
 cells={}
 for x,y,z,a in flat:
  for i in range(max(0,math.floor((min(x)-53)*20)),min(280,math.ceil((max(x)-53)*20))):
   for j in range(max(0,math.floor((min(z)+76)*20)),min(200,math.ceil((max(z)+76)*20))):
    u=53+(i+.37)/20;v=-76+(j+.59)/20
    if all((z[k]-v)*(x[k-1]-u)-(x[k]-u)*(z[k-1]-v)<0 for k in range(3)):
     assert (i,j)not in cells
     assert abs(y[0]-(-.608 if u<62 else -.41))<.00001
     cells[i,j]=y[0]
 assert len(cells)==56000,len(cells)
 print(tag,len(cells),'probes with one surface each,',round(sum(seam),3),'square metres of vertical seam')
if __name__=='__main__':verify(sys.argv[1])
