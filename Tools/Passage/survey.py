"""Find the stretches between entrances on the eleven Meridian roads."""
from pathlib import Path
import sys,csv
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent/'Meridian'))
import build as b
from build import V,Y,dist,level,pairwise
out=here/'Output'
out.mkdir(exist_ok=True)
def save(key,rows):
    with (out/(key+'.tsv')).open('w',newline='')as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
def line(k,at):
    b.board(k)
    for j,v in enumerate(b.run):
        if at<=v:return j,at
        at-=v
    raise ValueError(at)
def survey():
    doors=list(csv.reader((here.parent/'Meridian/Doors.tsv').read_text().splitlines(),delimiter='\t'))
    spans=[]
    for k,(title,w,pts) in enumerate(b.routes):
        b.board(k)
        access=[(0,'Start'),(sum(b.run),'End')]
        for key,j,s,a,z,t in doors:
            if int(key)==k:access.append((sum(b.run[:int(j)])+(float(a)+float(z))*.5,t))
        for (start,left),(end,right) in pairwise(sorted(access)):
            if end-start>360:spans.append((round(end-start,2),title,k,start,end,left,right))
    spans.sort(reverse=True)
    views=[]
    for index,(length,title,k,start,end,left,right)in enumerate(spans):
        for i,f in enumerate((.18,.5,.82)):
            j,t=line(k,start+f*(end-start))
            p=b.road(j,0,t)
            d=b.f[j]
            u=b.x[j]
            sign=1 if i<2 else -1
            aim=p+d*sign*27+u*[-7,9,0][i]+Y*(1.68+27*b.grade[j]*sign)
            views.append((f'{index:02d} {i}',*(p+Y*1.68),*aim,73))
        print(index,length,title,left,right)
    save('Spans',spans)
    save('Road',views)
if __name__=='__main__':survey()
