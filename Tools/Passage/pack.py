"""Build a portable Wickspan inspection guide from matched editor shots."""
from pathlib import Path
import csv, json, zipfile

here=Path(__file__).resolve().parent
out=here/'Output'
dest=here.parents[1]/'Concepts/Keelhouse/Passage'
views={r[0]:r for r in csv.reader((out/'Views.tsv').read_text().splitlines(),delimiter='\t')}
pins=[
 ('Gauge','Gauge',52,40,52,24),('Comb','Comb',132,49,132,78),
 ('Twist','Twist',324,64,324,45),('Splice','Splice',530,77,530,56),
 ('Winder','Spiral',676,77,604,102),('Test','Test',790,57,790,86),
 ('Spring','Spring',945,24,945,55),('Slip','Rain Lip',482,130,482,151)]
marks=''.join(f'<g tabindex="0" role="button" aria-label="{label}" data-key="{key}"><circle cx="{x}" cy="{y}" r="7"/><text x="{u}" y="{v}">{label}</text></g>'for key,label,x,y,u,v in pins)
rows=[]
def add(k,t,n):
    rows.append((k,t,n))
add('From the water','Waterline','The spiral wraps one and a half times around the store of finished cord. Look for the lantern above the coils.')
add('Crossing','Whole span','Gauge is on the left. Spring is on the right. The wooden paths in the foreground split towards Reed and Plume.')
add('From Bell','From Bell','Look along the basin from above the eastern road.')
add('From the fields','From the fields','Walk out of the reeds towards the drum to reach either high road.')
add('West turn','From Bellows','Leave Gauge walk to the left at the three copper rings.')
add('Gauge','Gauge gate','The opening runs straight through the old railing. Follow the overhead lines east.')
add('Return west','Return to Gauge','The landing flares to meet the angle of the road.')
add('East turn','From Kite Bridge','The higher gate opens on the left as you travel north towards Bell.')
add('Spring','Spring gate','Look west from the highest point of the crossing.')
add('Return east','Return to Spring','Check the join against the sloping edge of Spring arcade.')
notes={'Comb':'The teeth on the rack straighten the reed fibre.','Twist':'Three winders feed the strands into the line.','Splice':'Follow one colour around the other two.','Test':'The last plate shows the gauge between the two hanging weights.'}
for k in ['ropewalk184','Span 0','Comb','Comb detail','Span 2','Twist','Twist detail','Span 4','Splice','Splice detail','Span 6','Fork','Span 9','Test','Test detail','Span 11','ropewalk912']:
    if k.startswith('Span'):
        add(k,'Eastbound · '+str(round(float(views[k][2])-1.62))+' m high · '+k,'Sight along the overhead strands towards the next set of rings.')
    elif k.startswith('ropewalk'):
        add(k,('Western' if k.endswith('184') else 'Eastern')+' lettering','The Lettersea sign sits below the copper rings.')
    elif k=='Fork':
        add(k,'The fork','Turn left across the red stripe for the winding stairless descent. Keep straight to climb to Spring.')
    else:
        add(k,k,notes[k.split()[0]])
add('reed1489','Reed sign','The short inscription marks the way down to Rain Lip.')
add('Top','Top of the descent','The upper approach meets the timber run on a tangent.')
add('Winder','The spindle','Look inwards from the upper walk at the coils.')
for k,v in views.items():
    if k.startswith('Turn '):
        h=round(float(v[2])-1.68)
        add(k,f'Spiral · {h} m high','Watch the roads on the horizon as the deck sweeps around the drum.')
add('Yard','Across the coils','The cage holds the wound fibre inside the curve of the deck.')
add('Brook','Towards the reeds','Look down towards the field paths before the last loop.')
add('Look up','Under the windings','Look up the spindle through the rail from low on the spiral.')
add('Threads','Climbing back','The straight approach from the water meets the foot of the curve.')
add('Tangent','Lower approach','Look back towards the spindle from the bottom run.')
add('ropewalk1464','Lower sign','The ropewalk inscription repeats at the bottom of the climb.')
add('Slip','Rain Lip','Cross the short link to the original timber path. The striped swimming ramp is beside the landing.')
add('Shore','From the shore','Enter the lower landing from the field side.')
add('Swim','Beside the ramp','Check the width of the turn between the field path and the ramp.')
add('Exit','From the water ramp','Look towards the approach from low on the swimming ramp.')
for k in views:
    if k.startswith('Map '):
        add(k,k[4:]+' chart','Follow the amber line across the upper part of the chart. The loop with a short stem marks the descent to the field.')
assert len(rows)==len(views)==58 and set(r[0]for r in rows)==set(views)
html=(here/'guide.html').read_text(encoding='utf-8').replace('@pins@',marks).replace('@rows@',json.dumps(rows,ensure_ascii=False))
(dest/'Index.html').write_text(html,encoding='utf-8')
assert (out/'PriorOriginal.txt').read_text(encoding='utf-8-sig').splitlines()==(out/'PriorSaved.txt').read_text(encoding='utf-8-sig').splitlines()
notes="""WICKSPAN    /    KEELHOUSE    /    16 December 2026

Extract the entire folder and open Index.html. All images are local.
Use the diagram, menu or arrow keys. Drag the slider towards the left to see
the old scene. Some of the original cameras are standing in open air.

A ropewalk over the north basin
The longest two stretches in the road survey had 858 m and 829 m between
entrances. The new gates give both routes a turn towards the water.
The ropewalk takes reed fibre from the beds below. Workers straighten,
twist, splice and test a line on its way from Gauge to Spring. The long run
gives the crews room to lay out the strands. The winding drum stores the
finished cord. The displays are static.

Approximate distances and landmarks in Unity metres
Gauge walk      X 159    Y 80    Z 1480
Spring arcade   X 935    Y 98    Z 1480
Branch          X 688    Y 48    Z 1480
Rain Lip        X 637    Y  2    Z 1444
780 m across the basin, with a 330 m branch to the fields.
The diagram exaggerates slopes. Walking times assume a steady 2 m/s.

Checks in the locally saved editor scene
"""+(out/'SavedReport.txt').read_text(encoding='utf-8-sig')+"""
The maximum is the height difference in metres between consecutive probes.
The 425,652 older road samples had the same 810 flags before and after the
change. These checks cover sampled positions and a fixed clearance capsule.
They do not establish comfort in VR or clearance for every avatar.

Headset pass still to do
Approach the rings from each road. Pass another person on the spiral.
Return from the water and walk the short link in both directions.
Check the distant ropes, specular highlights and deck edges in stereo.
These are Unity editor views. No VRChat build or upload was made for this guide.
"""
(dest/'Notes.txt').write_text(notes,encoding='utf-8')
bundle=dest/'Wickspan.zip'
with zipfile.ZipFile(bundle,'w',zipfile.ZIP_DEFLATED)as z:
    for name in ('Index.html','Notes.txt'):
        z.write(dest/name,name)
    for key in views:
        for phase in ['Before','Saved']:
            name=f'{phase}/{key}.jpg'
            data=(dest/name).read_bytes()
            assert data.startswith(b'\xff\xd8') and data.endswith(b'\xff\xd9')
            z.writestr(name,data)
with zipfile.ZipFile(bundle)as z:
    assert len(z.namelist())==118 and z.testzip() is None
print(bundle,bundle.stat().st_size,'bytes')
