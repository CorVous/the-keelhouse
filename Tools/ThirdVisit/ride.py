"""Build two directions of travel from the actual Gale control points and the walking deck."""
from pathlib import Path
import csv,sys
p=Path(__file__).parent
out=p/'Output'
label=sys.argv[1] if len(sys.argv)>1 else 'Ride'
assert label.isalpha()
d=out/label
d.mkdir(exist_ok=True)
def read(name):
    with (out/(name+'.tsv')).open(encoding='utf-8-sig') as h:
        return list(csv.reader(h,delimiter='\t'))
def write(name,lines):
    (d/name).write_text(''.join(line+'\n' for line in lines),encoding='utf8')
survey=(p.parent.parent/'Assets/Nightjar/Keelhouse/Quarters/KeelDistance.cs').read_text(encoding='utf-8-sig').split('private void Survey(')[1].split('\n        }')[0]
survey='void Survey('+survey+'\n        }'
assert survey.count('details[j].enabled = far;')==1
survey=survey.replace('details[j].enabled = far;', 'details[j].forceRenderingOff = !far;')
(out/(label+'.cs.txt')).write_text((p/'Ride.cs.txt').read_text(encoding='utf-8-sig').replace('// SURVEY',survey).replace('Output/Ride/',f'Output/{label}/'),encoding='utf8')
if not (out/'Gale.tsv').exists(): sys.exit(0)
groups=['Long view '+str(k) for k in (1366,1365,1367,1368,648)]
groups+=sorted({r[1] for r in read('Gale') if r[0]=='L0'})
write('Groups.txt',list(dict.fromkeys(groups)))
points=read('Conductors')
gale=[(float(x),float(y),float(z)) for key,x,y,z in points if key=='Gale']
elm=sorted([(float(x),float(y),float(z)) for key,x,y,z in points if key=='Elm'],key=lambda a:a[2])
assert len(elm)==278
walk=[tuple((a+b)/2 for a,b in zip(i,j)) for i,j in zip(elm[::2],elm[1::2])]
lines=[]
def add(name,eye,aim,fov,reset):
    lines.append('\t'.join(map(str,(name,*eye,*aim,fov)))+('\treset' if reset else ''))
for tag,sgn in [('Out',1),('In',-1)]:
    last=None
    for j,(x,y,z) in enumerate(gale[:-1]):
        if not (x>1200 and -2250<=z<=-410 and (gale[j+1][2]-z)*sgn>0):continue
        if last is not None and abs(z-last)<10:continue
        add(tag+str(j),(x,y+1.6,z),(1695,123,-1290),76,last is None)
        last=z
    path=walk[::sgn]
    for j,(x,y,z) in enumerate(path[::3]):
        tx,ty,tz=path[min(3*j+12,len(path)-1)]
        if abs(tz-z)<1:break
        add('Walk'+tag+str(j),(x,y+1.6,z),(tx,ty+1,tz),68,j==0)
write('Route.tsv',lines)
print(len(groups),len(lines),lines[0],lines[-1])
