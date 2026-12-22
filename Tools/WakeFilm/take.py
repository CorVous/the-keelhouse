from pathlib import Path
import json,math,sys
base=Path(__file__).resolve().parent
out=base/'Output'
views={}
for f in ['Tenth/Traverse','Daywatch/Hero']:
 for line in (base.parent/(f+'.tsv')).read_text().splitlines():
  r=line.split('\t')
  if r:views.setdefault(r[0],list(map(float,r[1:8])))
def enqueue(job,takes):
 (out/(job+'.tmp')).write_text(''.join(json.dumps(t)+'\n' for t in takes))
 (out/(job+'.tmp')).rename(out/(job+'.queue'))
def take(name,a,b=None,sec=5,light=0,ride=False,line=0,rail=(0,0),phase=0,frames=None,width=1920):
 if b==None:b=a
 if type(light)!=tuple:light=(light,light)
 return dict(name=name,a=[*a,light[0]],b=[*b,light[1]],frames=frames or round(sec*24),width=width,railStart=rail[0],railEnd=rail[1],ride=ride,line=line,phase=phase)
def scout(job,items):
 takes=[]
 for k,(key,x) in enumerate(items.items()):
  t=take(f'{job}{k:03d}',x,frames=1,width=480) if type(x)==list else dict(x,name=f'{job}{k:03d}',frames=1,width=480)
  takes.append(t)
 (out/(job+'.txt')).write_text('\n'.join(items))
 enqueue(job,takes)
if __name__=='__main__':
 scout('atlas',views)
 scout('offshore',dict(p1=[-3300,350,-5500,150,190,-500,48],p2=[-2400,110,-3900,350,560,-700,57],p3=[2950,550,-5180,250,340,-1000,50],p4=[100,60,-5400,250,450,-2400,49],p5=[5500,1150,6000,200,390,70,51],p6=[4300,1600,0,130,430,0,52],p7=[0,2120,-5780,250,390,0,54],p8=[4700,190,-3690,160,460,-400,47],p9=[0,50,4950,190,250,2910,62],p10=[1800,780,4300,100,190,-570,59],p11=[-1570,20,-2500,170,300,100,54],p12=[-2800,530,2910,280,200,0,57]))
