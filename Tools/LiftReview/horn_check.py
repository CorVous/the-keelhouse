"""Independent geometry check, without launching Unity. Run in PowerShell 7."""
from math import sin, cos, pi, radians, hypot
from collections import Counter

for n, (radius, length, flare, height, angles) in enumerate([
    (12.4,73,22.4,46,range(-22,23)),
    (9.8,57,16.6,48,[105]),
    (14.1,80,25.8,49,[-58]),
]):
    edges=Counter()
    def quad(*q):
        for x,y in zip(q,q[1:]+q[:1]):
            edges[x,y]+=1
    clearance=100
    for i in range(26):
        t=max(0,i-1)/24
        e=t*t*(.3+.7*t)
        for j in range(72):
            a,b=2*(i*72+j),2*(i*72+(j+1)%72)
            c,d=a+144,b+144
            if i<25:
                quad(a,c,d,b)
                quad(a+1,b+1,d+1,c+1)
            if i==0: quad(a,b,b+1,a+1)
            if i==25: quad(a,a+1,b+1,b)
            angle=j*pi/36
            if i:
                assert length-18.4*(.6*t+2.1*t*t)*cos(angle)>0
            y=e*(8 if n==1 else 12)+(radius+e*flare)*cos(angle)
            z=(radius+e*flare)*sin(angle)
            for degrees in angles:
                angle_r=radians(degrees)
                u=y*cos(angle_r)-z*sin(angle_r)+height-42
                w=y*sin(angle_r)+z*cos(angle_r)
                clearance=min(clearance,hypot(max(-.5-u,u-3,0),max(abs(w)-2.125,0)))
    assert all(count==1 and edges[y,x]==1 for (x,y),count in edges.items())
    assert len(edges)==72*52*4
    assert clearance>.5
    print(f'Horn {n} manifold, open bore, minimum sampled wall vertex gap to deck envelope {clearance:.2f} m')
