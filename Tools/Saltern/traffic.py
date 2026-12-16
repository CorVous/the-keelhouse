"""Check new oriented boxes against the original approach centrelines and both lane edges."""
from pathlib import Path
from math import sin,cos,radians,dist,ceil,hypot
import csv,ast
here=Path(__file__).resolve().parent
out=here/'Output'
concepts=here.parents[1]/'Concepts/Keelhouse'
def rows(file):return list(csv.reader(file.open(encoding="utf-8-sig"),delimiter='\t'))
paths={a[0]:list(map(ast.literal_eval,a[1:]))for a in rows(concepts/'Harp/Paths.tsv')if a[0]in [
    'North slip','East brine 5','West brine 5','Harp crest','Harp collector']}
for a in rows(concepts/'Waders/Locations.tsv'):
    if 'North slip' in a[0]:paths[a[0]]=list(map(ast.literal_eval,a[3:]))
assert len(paths)==7
boxes=[]
for row in rows(out/'Contacts.tsv'):
    x,y,z,u,v,w,deg=map(float,row[1:])
    c,s=abs(cos(radians(deg))),abs(sin(radians(deg)))
    boxes.append((row[0],x,y,z,u/2,(v*c+w*s)/2,(w*c+v*s)/2))
total=0
for name,line in paths.items():
    count=0
    for a,b in zip(line,line[1:]):
        length=dist(a,b)
        ux,uz=b[0]-a[0],b[2]-a[2]
        radius=hypot(ux,uz)
        if radius<.00001:continue
        n=ceil(length/.18)
        for i in range(n+1):
            X,Y,Z=(u+(v-u)*i/n for u,v in zip(a,b))
            for d in (-.64,0,.64):
                xx,zz=X+d*uz/radius,Z-d*ux/radius
                count+=1
                if xx>526.2 or zz<3844.8:continue
                for tag,x,y,z,u,v,w in boxes:
                    if y-v>Y+2.09 or y+v<Y+.03:continue
                    # Full horizontal radius, enclosing each tilted contact in world axes.
                    assert hypot(max(0,abs(xx-x)-u),max(0,abs(zz-z)-w))>.31,(tag,name,xx,zz)
    total+=count
    print(name,count)
print('Clear samples',total)

