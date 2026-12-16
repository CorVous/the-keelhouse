from plan import *
import struct
def test(i,k):
    slope=(points[i+1][0]-points[i][0])/(points[i+1][2]-points[i][2])
    candidates=[]
    nv=int((out/'Specs.tsv').read_text().splitlines()[10+k].split('\t')[5])
    for x,y,z in struct.iter_unpack('<fff16x',(out/('Draw '+str(k+1)+'.bin')).read_bytes()[:nv*28]):
        gap=(-1.13-x+slope*z)/sqrt(1+slope*slope)
        candidates.append((gap,x,y,z))
    for lo,hi in ((0,1.24),(1.24,3)):
        print(k,*[round(t,3) for t in min(r for r in candidates if lo<r[2]<=hi)])
for k,i in enumerate(rigs):test(i,k)
