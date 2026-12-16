"""Estimate switches over actual path samples. Camera projection approximation only."""
from pathlib import Path
import csv,math,ast,collections
here=Path(__file__).resolve().parent
def read(f):return list(csv.reader(f.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
def run(name):
    out=here/'Output'/name
    planting=collections.defaultdict(list)
    for key,i,x,y,z,s,r in read(out/'Positions.tsv'):
        planting[key].append(((float(x),float(y),float(z)),float(s),float(r)))
    walks=read(here/'Routes.tsv')
    tally=[]
    for fov,bias in [(70,2),(95,1),(110,1)]:
        f=bias/(2*math.tan(math.radians(fov*.5)))
        total=diff=peak=old=new=pos=flips=0
        guard=min(g[0][1]*f-g[0][2]for g in planting.values())
        for walk in walks:
            last=None
            for item in walk[1:]:
                x,y,z=ast.literal_eval(item)
                view=(x,y+1.62,z)
                pos+=1
                mismatches=0
                states=[]
                for group in planting.values():
                    p,cut,r=group[0]
                    batch=math.dist(p,view)<cut*f
                    states.append(batch)
                    new+=int(batch)*(len(group)-1)
                    for loc,limit,_ in group[1:]:
                        detailed=math.dist(loc,view)<limit*f
                        mismatches+=int(batch!=detailed)
                        old+=int(detailed)
                        total+=1
                diff+=mismatches
                peak=max(peak,mismatches)
                if last is not None:
                    flips+=sum(a!=b for a,b in zip(last,states))
                last=states
        line=(name,len(walks),pos,fov,bias,total,diff,peak,old,new,round(guard,2),flips)
        print(*line);tally.append(line)
    with (out/'PathCheck.tsv').open('w',newline='')as f:csv.writer(f,delimiter='\t').writerows(tally)
if __name__=='__main__':
    for name in ['Fine','Tight','Wide']:run(name)
