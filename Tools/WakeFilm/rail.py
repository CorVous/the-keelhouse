from find import *
import re
def route(i):
 rows=(out/f'rail{i}.txt').read_text().splitlines()
 return [list(map(float,re.findall(r'[-\d.]+',r))) for r in rows[1:]]
def nearest(points,v):
 return min(range(len(points)),key=lambda j:sum((u-w)**2 for u,w in zip(points[j],v[:3])))
def oncar(i,j,eye,look,fov):return take('travel',[*eye,*look,fov],line=i,rail=(j,j),ride=True,light=350)
if __name__=='__main__':
 places={}
 for i in range(3):
  p=route(i)
  print(i,len(p),(out/f'rail{i}.txt').read_text().splitlines()[0])
  for name,v in views.items():
   if name.startswith('Rail'+str(i)+'_'):
    j=nearest(p,v)
    if j<5 or j>len(p)-5:continue
    places[name+'_'+str(j)]=oncar(i,j,[0,1.65,0],[0,1.5,10],70)
    if i==2 or i==1:
     places[name+'a'+str(j)]=oncar(i,j,[0,1.7,-.5],[-6,0,3],68)
     places[name+'b'+str(j)]=oncar(i,j,[0,1.6,-1.6],[5,0,5],65)
     places[name+'c'+str(j)]=oncar(i,j,[9,5,12],[0,1,0],45)
 scout('car',places)
