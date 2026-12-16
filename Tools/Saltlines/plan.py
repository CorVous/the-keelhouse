"""Layout derived from the installed Harp collector path, in metres."""
import ast,csv
from pathlib import Path
from math import *
here=Path(__file__).resolve().parent
out=here/'Output'
out.mkdir(exist_ok=True)
def save(name,rows):
    with (out/(name+'.tsv')).open('w',newline='')as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
track=next(r for r in csv.reader((here.parent/'Horizon/Routes.tsv').read_text().splitlines(),delimiter='\t')if r[0]=='Harp collector')
points=list(map(ast.literal_eval,track[2:-1]))
assert len(points)==48
bays=[i for i in range(4,43)if i not in (8,14,17,19,20,21,22,23,28,32,38)]
rigs=[5,10,15,25,34,40]
def at(i,t=.5,x=0,y=0,z=0):
    a,b=points[i:i+2]
    return tuple(round(a[j]*(1-t)+b[j]*t+d,5)for j,d in enumerate((x,y,z)))
views=[]
def photo(k,a,b,lens=64):
    views.append((k,*a,*b,lens))
for n,i in enumerate(rigs,1):
    photo('Grade '+str(n),at(i,.36,-.27,1.62),at(i,.5,-1.92,1.52),61)
    photo('Winder '+str(n),at(i,.54,-.58,1.64),at(i,.5,-1.9,1.72),52)
    photo('Draw '+str(n),at(i,.405,-1.49,1.72),at(i,.5,-3.34,.75+n*.107),54)
    photo('Approach '+str(n),at(i-1,.45,.16,1.62),at(i,.46,-1.89,1.82),65)
photo('Crystal lip',at(9,.32,-1.43,1.6),at(9,.43,-2.96,.48),53)
photo('Wood and salt',at(13,.67,-1.07,1.35),at(13,.795,-1.69,1.13),46)
photo('Oldest',at(36,.9,-.45,1.57),at(37,0,-2.65,1.11),60)
photo('Backwash',at(30,.46,-5.89,.88),at(30,.51,-1.05,.47),58)
photo('Sluices',at(10,0,0,1.61),at(11,0,-6,4),76)
photo('Northbound',at(41,0,0,1.6),at(38,0,-3,6),73)
photo('Gate',at(17,.5,5,1.65),at(17,.5,-5,1.08))
photo('Salt wall',(565,24.5,3425),(491,29,3531),63)
photo('Upper reach',at(25,.12,9,5.6),at(26,.3,-1.85,1.25),54)
photo('Under the rack',at(26,.27,-.98,1.56),at(26,.59,-3.44,5),80)
save('Views',views)
save('Samples',[('Walk',*at(i,t/48,x))for i in range(3,44) for t in range(48)for x in (-1.13,-.55,0,.55,1.13)]+[('Cross',*at(17,.5,x*.1))for x in range(-71,72)])

