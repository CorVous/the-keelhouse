import sys
sys.path.insert(0,".")
from Tools.Transit.Replay.replay import lines
from pathlib import Path
from math import *
home=Path('Concepts/Keelhouse/Mile')
g=list(lines('Keelhouse'))[2]
assert g['title']=='Keelhouse Gale'
path=[complex(p[0],p[2])for p in g['route'][:g['starts'][8]+1]]
def frame(i,off):
 d=path[min(len(path)-1,i+5)]-path[max(0,i-5)]
 d/=abs(d)
 return path[i]-1j*d*(off-6),d
def vec(a,y):return [round(a.real,4),y,round(a.imag,4)]
(home/'Track.tsv').write_text('\n'.join('\t'.join(map(str,[i,*vec(frame(i,0)[0],68.5),*vec(frame(i,0)[1],0)]))for i in range(len(path))))
