"""Regenerate only the two rail openings, the nine chart strokes and the shared contact surface."""
from cross import *
from menders import *
import menders as m
def gate(k):
    p,j,t,u,f,g=loc(k,1480)
    return p,j,t,u,f,g,b.width/2
if __name__=='__main__':
    import hashlib
    out.mkdir(exist_ok=True)
    m.home=out
    b.out=out
    for k,label in ((6,'Winding east'),(8,'Winding west')):
        p,j,t,u,f,g,r=gate(k)
        b.gaps[k,j,-1]=[(t-3.22,t+3.22,label)]
    original=b.chart
    def add_chart(o,k):
        original(o,k)
        if b.far:return
        if k==6:o=o+Z*2.52-X*.58
        q=o+Z*((1480+110)*.00056)
        a=q+X*((gate(8)[0][0]-493)*.00258)
        d=q+X*((gate(6)[0][0]-493)*.00258)
        beam(a+Y*.033,d+Y*.033,.048,.017,'ffc35a',Y)
        v=q+X*((688-493)*.00258)
        beam(v+Y*.034,v+Y*.034-Z*.155,.04,.012,'ffc35a',Y)
        for p in (a,d,v-Z*.155):
            rod(p+.027*Y,p+.046*Y,.055,'f38335',10)
        rod(v+.031*Y,v+.048*Y,.083,brass,12)
        rod(v+.046*Y,v+.051*Y,.048,blue,10)
    # gate() sets route globals. During chart generation the road construction is complete.
    b.chart=add_chart
    for far in (False,True):
        b.far=far
        begin()
        for k in range(len(b.routes)):b.mainroads(k)
        for k,o in enumerate(b.pool):b.plaza(k,o)
    def put(name,data):
        with (out/name).open('wb')as f:
            for tri in data:
                for p in tri:f.write(struct.pack('<fff',*p))
    put('Joints.bin',b.contact)
    prior={a[0]:a for a in csv.reader((here.parent/'Meridian/Output/Specs.tsv').read_text().splitlines(),delimiter='\t')}
    changed=[v for v in models if prior[v[0]][7]!=v[7]]
    print([v[0] for v in changed])
    assert len(changed)==13
    save('Altered',changed)
    print('contacts',len(b.contact))
