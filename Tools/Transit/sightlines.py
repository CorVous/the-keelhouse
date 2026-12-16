"""Check the rehearsal pier against the saved Salt route and write camera stations."""
from Replay.replay import lines, split, project
import math, re
path=project/"Concepts/Keelhouse/Sighting"
path.mkdir(exist_ok=True,parents=True)
docs=split((project/'Assets/Scenes/Keelhouse Trials.unity').read_bytes())
mesh=project/'Assets/Nightjar/Keelhouse/Transit/Trials daymarks.asset'
guid=re.search(rb'guid: (\w+)',mesh.with_suffix('.asset.meta').read_bytes())[1]
base=83167200225665100
assert b'Trials daymarks' in docs[1,base]
assert b'60.65, y: 0, z: -0.61' in docs[4,base+1]
assert b'fileID: 83167200225665101}' in docs[4,1125332417]
assert guid in docs[33,base+4]
assert b'670c120096138334bba5b59086241ce6' in docs[23,base+2]
assert sum(guid in d for (t,i),d in docs.items() if t==33)==1
routes=list(lines('Keelhouse Trials'))
assert len(routes)==3 and routes[1]['title'].endswith('Salt')
route=routes[1]["route"][2:23]
def heading(i):
 if i<=0:return complex(0,1)
 if i>=20:return complex(0,-1)
 delta=complex(route[i+1][0]-route[i-1][0],route[i+1][2]-route[i-1][2])
 return delta/abs(delta)
def angle(i):
 q=heading(i-1)+4*heading(i)+heading(i+1)
 return math.degrees(math.atan2(q.real,q.imag))
out=[]
for k,i in enumerate([0,4,7,10,13,16,20]):out.append(f'{k}\t{route[i][0]}\t{route[i][2]}\t{angle(i)}')
(path/'poses.tsv').write_text('\n'.join(out))
print(out)
# Bound by the larger side and end of the Trials car, including its trim.
for row,shift in zip(routes,[17,0,-17]):
 assert all(abs(a[0]-b[0]-shift)<.0001 and a[1:]==b[1:] for a,b in zip(row['route'][2:23],route))
def location(i):return complex(route[i][0],route[i][2])
nearest=-100
for j in range(20):
    a=location(j)
    step=location(j+1)-a
    entry=(location(j+1)-location(j-1))*.5 if j else step
    end=(location(j+2)-a)*.5 if j<19 else step
    for n in range(101):
        f=n/100
        g=1-f
        pos=a+step*f*f*(3-2*f)+(entry*g-end*f)*f*g
        rear,nose=heading(j),heading(j+1)
        d=g*rear+f*nose+((heading(j-1)-rear)*g**3+(heading(j+2)-nose)*f**3+(nose-rear)*(g**3-f**3))/6
        projected=pos.imag+(1.92*abs(d.real)+3.38*abs(d.imag))/abs(d)
        nearest=max(nearest,projected)
gap=-1.51-nearest
assert gap>.1,gap
print(f'Sampled separation between car envelope and nearest clamp plane {gap:.3f} m')

