from pathlib import Path
import re,struct,math
path=Path('Assets/Nightjar/Keelhouse/Lettersea/524b7d2af401c33570f928d962cef4d6.asset')
data=path.read_text()
def stream(k):return bytes.fromhex(re.search(k+r': (\w+)',data)[1])
v=list(struct.iter_unpack('<fff16x',stream('_typelessdata')))
cuts=[0]*3
for ids in struct.iter_unpack('<HHH',stream('m_IndexBuffer')):
 x,y,z=[sum(axis)/3-o for axis,o in zip(zip(*(v[i] for i in ids)),(1273.4076,111.592,-1335.63))]
 n=round(x/2.08)
 if abs(n)<=1 and .008<y<.98 and -.4<x-n*2.08<.65 and abs(z)<.46 and (z>-.423 or x-n*2.08>.39):cuts[n+1]+=1
print('Triangles separated',cuts)
assert min(cuts)>350 and max(cuts)-min(cuts)<30
r=[]
for i in range(1001):
 dy=159.48097+.17-(165.14-5.61+2.46*i/1000)
 r.append(math.sqrt(2.48**2-dy**2))
assert min(r)>.67 and max(r)<math.hypot(417.75-414.07945,1487.2-1486.3619)-1.2
print('Crosshead range',min(r),max(r))


