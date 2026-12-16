"""Rebuild the local inspection copy from matching Unity cameras."""
import json,zipfile,shutil
from plan import *
from cast import signs,grades,strokes
dest=here.parents[1]/'Concepts/Keelhouse/Saltlines'
def mark(k):
    label=signs[k]
    lines=' '.join(f'M{25+27*x:.2f},{25-27*y:.2f}L{25+27*a:.2f},{25-27*b:.2f}'for x,y,a,b in strokes(label))
    return f'<button id="g{k}" style="--t:#{grades[k]}" aria-label="Grade {k+1}, {label}"><svg viewBox="0 0 50 50" aria-hidden="true"><circle cx="25" cy="25" r="22" stroke="currentColor" fill="none"/><path d="{lines}" stroke="currentColor" fill="none" stroke-width="3" stroke-linecap="round"/></svg><span>{k+1} · {label}</span></button>'
notes=['Look down at the weights just touching the brine.','The second draw has three pale crystals on each line.','This arm stands at the last sampling point before Dune Crossing.','Past the lifting house, the new growth starts to show a pink edge.','Look for the single stroke above the fork. It identifies the fifth basket.','The heaviest strings have been wound highest. Follow the paired stroke to the sorting table.']
other=['The shelf thickens where the brine falls into the channel.','Short patches of salt interrupt the timber grain on the wet side of the rail.','Look below the metal collar for a fringe of old salt.','The view from the brine side shows deposits lapping over the stone.','Keep to the lower walk to reach the next sampling arm.','Look back along the collector towards the hull.','The open bay here carries the Dune crossing through the rack.','Follow the rust coloured curtains down to the lower path.','The open truss supports the weight of the channel and the hanging rack.','Look up along the falling threads of brine to see the salt on the rack.']
rows=[]
for j,(title,*_)in enumerate(views):
    k=j//4
    if j<24:
        detail=[notes[k],f'The letter on this bronze plate reads {signs[k]}. Count the studs around the top.',f'Three cords carry {k+2} large crystals each. Look at the square recesses in their faces.',f'Draw {k+1} from the gauging stairs side. Watch for the red wheel on the wet rail.'][j%4]
    else:detail=other[j-24]
    rows.append((title,detail))
assert len(rows)==34
page=(here/'gallery.html').read_text(encoding='utf-8-sig').replace('@rows@',json.dumps(rows)).replace('@marks@',''.join(mark(k)for k in range(6)))
(dest/'Index.html').write_text(page,encoding='utf-8')
for name,src in [('Baskets','Baskets'),('Scale','Grade')]:
    shutil.copyfile(dest.parent/'Six grades'/'After'/(src+'.jpg'),dest/(name+'.jpg'))
(dest/'Notes.txt').write_text("""The Six Draws   /   Local editor review
Extract the folder and open Index.html. Select a symbol to compare sampling rigs.
Start at the gauging stairs and follow the lower walk towards North Point.
The six signs use the same strokes as the weigh house baskets.

The 34 pictures in each set were taken in Unity. Before shows the previous
walk. Saved uses normal detail selection. Far forces the distant models
for this addition only. The two weigh house photographs are from Six grades.

The lower walk was sampled along five tracks at 48 positions per bay,
with a separate crosswalk at Dune. Floor height and avatar-sized colliders
were checked first. A second pass checked temporary colliders built from
both visible models using a radius of 40 cm. No new colliders were saved.
The numbers below are editor samples. Please check shoulder room, the
approach to the third wheel and changes of detail in a headset.

"""+(out/'SavedReport.txt').read_text(encoding='utf-8-sig')+"""
The detailed set has 136,246 triangles across 16 groups. The complete
distant set has 6,960 triangles. The new meshes share an existing material.
No textures were added. No upload or full client performance test was run.
""",encoding='utf-8')
files=['Index.html','Baskets.jpg','Scale.jpg','Notes.txt']+[phase+'/'+key+'.jpg' for phase in ('Before','Saved','Far') for key,_ in rows]
assert all((dest/f).stat().st_size>300 for f in files)
z=dest/'The Six Draws.zip'
with zipfile.ZipFile(z,'w',zipfile.ZIP_DEFLATED)as arc:
    for f in files:arc.write(dest/f,f)
with zipfile.ZipFile(z)as arc:
    assert arc.testzip() is None and arc.namelist()==files
print(z,len(files),z.stat().st_size)
