"""Check serialized changes and compare actual editor-exported water faces."""
import sys,re,math
from clip import *
sys.path.insert(0,'Tools')
from Range.verify import split,git
project='Assets/Scenes/Keelhouse.unity'
scene=Path(project)
base=split(git('show','14f1b9ae:'+project))
snap=split((folder/'Preflight.unity').read_bytes())
saved=split(scene.read_bytes())
assert base.keys()==snap.keys()==saved.keys()
background={k for k in base if base[k]!=snap[k]}
assert all(k[0]==114 and base[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==snap[k]for k in background)
print('Pre-existing editor normalization on reload',len(background))
assert all(saved[k] in (snap[k],base[k])for k in background)
delta={k for k in snap if snap[k]!=saved[k] and k not in background}
r,f=(23,967754566),(33,1199326614)
assert delta=={r,f},delta
assert snap[r].replace(b'  m_Enabled: 1\n',b'  m_Enabled: 0\n')==saved[r]
guid=re.search(rb'guid: (\w+)',Path('Assets/Nightjar/Keelhouse/Ripple/Pool margins.asset.meta').read_bytes())[1]
assert re.sub(rb'guid: \w+',b'guid: '+guid,snap[f])==saved[f]
print('Only the old water renderer and sea mesh reference changed after preflight.')
new=[list(map(float,r))for r in csv.reader((folder/'Saved.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t')]
assert [a for a in data if a[0]]==[a for a in new if a[0]]
assert len(new)==len(data)-5+31+16
assert sum(area(triangle(row))==0 for row in new)==16+sum(area(triangle(row))==0 for row in data)
for rect in pools:
 assert abs(overlaps(new,rect))<.001
for rect in [flood,(-260,320,-360,380)]:
 expected=overlaps(data,rect)-sum(area(cut([(x,a),(x,b),(y,b),(y,a)],rect)[1])for x,y,a,b in pools)
 assert abs(overlaps(new,rect)-expected)<.01
# Intersect the actual triangles along horizontal slices. Reject both overlaps and holes.
def span(t,z):
 xs=[x+(u-x)*(z-y)/(v-y)for (x,y),(u,v)in zip(t,t[1:]+t[:1]) if min(y,v)<=z<max(y,v)]
 return sorted(xs) if len(xs)==2 else []
window=(-218,288,-269,350)
tri=[triangle(r)for r in new if near(r,*window)and area(triangle(r))>0]
tri.extend([[(x,a),(x,b),(y,b),(y,a)]for x,y,a,b in pools])
ends=sorted({z for t in tri for x,z in t if -269<=z<=350}|{-269,350})
cuts=sorted({lo+(hi-lo)*k for lo,hi in zip(ends,ends[1:])for k in [.001,.5,.999]}|{i+.12345 for i in range(-269,350)})
original=[triangle(r)for r in data if near(r,*window) and area(triangle(r))>0]
def intervals(geometry,z):
 result=[]
 for left,right in sorted(s for t in geometry if (s:=span(t,z)) and s[1]>-218 and s[0]<288):
  if result and left<result[-1][1]+.001:
   assert abs(left-result[-1][1])<.001,(left,result[-1],z)
   result[-1][1]=min(right,288)
  else:result.append([max(-218,left),min(right,288)])
 return result
error=0
for z in cuts:
 expected=intervals(original,z)
 actual=intervals(tri,z)
 assert expected and len(actual)==len(expected)
 if z<=215:assert expected==[[-218,288]]
 for o,a in zip(expected,actual):
  error=max(error,abs(o[0]-a[0]),abs(o[1]-a[1]))
assert error<.001,error
print('Single layer, preserving the immersed tube opening, across',len(cuts),'transects. Maximum join mismatch',error,'metres')
