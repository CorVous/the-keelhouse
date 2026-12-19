"""Check the edited triangle against Dive's exported water, without Unity."""
from pathlib import Path
from collections import Counter
from math import atan, degrees, isclose

source=Path(__file__).resolve().parent.parent/'Dive/Output/Ocean.tsv'
rows=[list(map(float,r.split())) for r in source.read_text(encoding='utf-8-sig').splitlines()]
q=rows[394]
assert q[0]==0 and q[2::3]==[-.608]*3
a,b,c=list(zip(q[1::3],q[3::3]))
nw,ne,sw,se=(996.7,-1446),(999.3,-1446),(996.7,-1453),(999.3,-1453)
def area(a,b,c):
    return ((b[1]-a[1])*(c[0]-a[0])-(c[1]-a[1])*(b[0]-a[0]))*.5
faces=[(a,b,ne),(a,ne,nw),(b,c,se),(b,se,ne),(c,sw,se),(c,a,sw),(a,nw,sw)]
assert all(area(*v)>0 for v in faces)
lost=area(a,b,c)-sum(area(*v) for v in faces)
assert isclose(lost,18.2,abs_tol=.00001)
edges=Counter((i,j) for face in faces for i,j in zip(face,face[1:]+face[:1]))
assert {e for e in edges if not edges[e[::-1]]}=={(a,b),(b,c),(c,a),(ne,nw),(nw,sw),(sw,se),(se,ne)}
def height(s):return .329-min(13,max(0,s))*6/13
def inside(x,s,y):
    if not -.01<s<18.32:return False
    if s<13:return abs(x)<1.32 and height(s)-.19<=y<=height(s)+3.09
    return abs(x)<2.65 and -5.86<=y<=-2.57
for i in range(1821):
    s=i*.01
    for x in (-.56,0,.56):
        for h in (0,.045,.55,1.68,2.45):assert inside(x,s,height(s)+h)
    assert not inside(0,s,height(s)-.33)
    assert not inside(0,s,height(s)+3.31)
    assert not inside(2.75,s,height(s))
    if s<=13 and 0<=-.608-height(s)<=3:
        assert 1.8<=s<=8.8
for x in [-1.75,-.69]:
    for s in [14.91,16.29]:
        for h in [.05,.55,1.74,2.49]:assert inside(x,s,height(s)+h)
assert -.32 < height(1.8)-.32+.608 <0
assert height(8.8)+3 < -.608 < height(8.8)+3.30
print(f'PASS water opening {lost:.2f} m2, 7 faces, original exterior edges, ramp {degrees(atan(6/13)):.2f} degrees, 1821 dry samples, seats, sea above and below hull.')
