"""Package the comparison and Lettersea road key. No Unity assets leave the project."""
from build import *
import json,zipfile
dest=here.parents[1]/'Concepts/Keelhouse/Meridian'
index=(here/'guide.html').read_text(encoding='utf8')
def coords(p):return (150+(p[0]-493)*.169,252-(p[2]+110)*.064)
def loc(p):return '%.2f,%.2f'%coords(p)
chart=['<svg id="roads" role="group" aria-label="Main roads" viewBox="0 0 300 492">']
for name,w,chain in routes:
 chart.append('<polyline points="'+' '.join(map(loc,chain))+'" fill="none" stroke="#f3cd84" stroke-width="3"/>')
signs=[]
for i,(p,n,key) in enumerate(zip(pool,names,local)):
 title=key.capitalize()
 x0,y0=coords(p)
 x1,y1=[(0,-21),(-38,29),(36,27),(-36,27),(32,27),(34,24),(-35,27),(-26,-17),(24,-17)][i]
 word=terms[key]
 commands=''.join(f'M{42+a*27:.2f} {18-b*27:.2f} L{42+c*27:.2f} {18-e*27:.2f}' for a,b,c,e in strokes(word))
 action=f"go('{n} plan')"
 signs.append(f'<button onclick="{action}"><svg class="sign" aria-hidden="true" viewBox="0 0 84 36"><path d="{commands}" stroke="currentColor" fill="none" stroke-width="2.3"/></svg><span>{title} · {word}</span></button>')
 chart.append(f'<g tabindex="0" role="button" aria-label="{title}" onclick="{action}" onkeydown="if(event.key===\'Enter\'){action}"><circle cx="{x0}" cy="{y0}" r="7" fill="#ed713e" stroke="#ffdc9b"/><text x="{x0+x1}" y="{y0+y1}" font-size="13" text-anchor="middle" fill="#ffdc9b">{title}</text></g>')
chart.append('</svg>')
def describe(key):
 for j,n in enumerate(names):
  if key.startswith(n+' ')and key.split()[-1] in ['letters','eye','plan','chart']:
   kind=key.split()[-1];p=pool[j]
   name=local[j].capitalize()
   return [key,name+' · '+dict(letters='Lettersea',eye='on foot',plan='overhead',chart='the chart')[kind],
     f'{name} ({terms[local[j]]}) at X {p[0]}, Y {p[1]}, Z {p[2]}. '+dict(
     letters='Read the plaque on the ground, then follow the paired arrows.',
     eye='The pale upper rail turns around the outside of the landing.',
     plan='Compare the old yellow lines with the new pattern of exits.',
     chart='The yellow ring picks out this junction. The little inscription beside the roads names it.')[kind]]
 return [key,key,notes[key]]
notes={
 'Seed run foot':'Take the narrower span under the old sign to the growing beds.',
 'West return':'The two lamps stand where the dark ramp meets the edge of the high road.',
 'Seedfall':'The crossing drops towards the seed beds. Look for the leaning tower.',
 'Gills':'The opening to the Gills is on the side away from the big reef.',
 'Splice pier':'Turn off the Towpath for the high pier.',
 'Lark watch':'The flank of the pier opens towards the rescue watch.',
 'Heel':'See how the long approach meets the door and the station stairs.',
 'Towpath foot':'The last two short rails turn in towards the timber descent.',
 'Swing bridge':'The opening is beside the folding mechanism.',
 'Harbour arm foot':'Keep going around the horns along the narrow return.',
 'Derricks':'The old derrick base protrudes into the road. Pass on the inside.',
 'South wash':'Take the lower turn towards the White Forest.',
 'Draft':'This is the feeder to the coast near Draft.',
 'North wash':'The short lamps show the return towards the forest.',
 'Pools gate':'Look for a pair of lamps at the entrance to the Pools walk.',
 'Clay gate':'Take the Clay branch over the water.',
 'Slings':'The climb begins on the joint itself. Step onto the slope between the lamps.',
 'Kite bridge':'Follow the branch past the trusses.',
 'Strainer':'The side deck here is particularly narrow.',
 'Gauge':'This turn joins the western arc.',
 'Wind':'Look for the wind deck on the outside of Head Reach.',
 'Neap':'This timber walk leads down into Forewater.',
 'Ebb':'The western ramp leads out towards the dial.',
 'Tube':'The first turn off the Needle road leads into the covered passage.'}
keys=[r[0]for r in csv.reader((out/'Views.tsv').read_text().splitlines(),delimiter='\t')]
assert len(keys)==len(set(keys))==50
keys.remove('Gauge chart')
keys.insert(0,'Gauge chart')
rows=[describe(k)for k in keys]
index=index.replace('@rows@',',\n'.join(json.dumps(r,ensure_ascii=False)for r in rows)).replace('@chart@',''.join(chart)).replace('@signs@',''.join(signs))
(dest/'Index.html').write_text(index,encoding='utf-8')
report=(out/'Verified.txt').read_text(encoding='utf-8-sig')
assert 'All 94 meshes' in report and '0 through and 0 doorway flags' in report
(dest/'Notes.txt').write_text("""The Meridian charts

Extract the entire folder. Open Index.html and drag the slider across the view.
Select a glyph or a red dot to see the junction. The high Salt road and local side
walks are outside the scope of the map. The map distorts distances so that the
two sides of the basin are easy to distinguish.

On foot
Approach the signs from the same side as the ramp you want. The gold mark on
each chart shows your current junction. Lettersea on the cream arrows names
the next junction or the destination down the road. Small hooded lamps stand
at side openings. The central map is 5.22 m across.

Saved scene tests
"""+report+"""
The 425,652 positions include 219,576 on 22 continuous routes and 1,616 along
the centre of 43 doors and landings. Those subsets had no flags. The rest
include intentionally straight test lines across stair frames, signposts and
the raised side of the Slings ramp. These still have contacts and changes of
height. At Slings use the mouth of the wooden bridge. A second test traced
each straight piece of new rail from both sides. The original rail at the
Needle and the existing Crown split are outside those measurements.

Please try the narrow turns from the waterline and the two station approaches
with a friend in VR. Check low eye heights and shimmer on the small symbols.
This is an editor comparison guide. No VRChat scene, client or build is included.
""",encoding='utf-8')
files=['Index.html','Notes.txt']
for key in keys:
 for phase in ['Before','Saved']:
  name=phase+'/'+key+'.jpg'
  assert (dest/name).read_bytes()[:2]==b'\xff\xd8'
  files.append(name)
with zipfile.ZipFile(dest/'Meridian.zip','w',zipfile.ZIP_DEFLATED)as z:
 for name in files:z.write(dest/name,name)
with zipfile.ZipFile(dest/'Meridian.zip')as z:
 assert z.testzip() is None and len(z.namelist())==102
 print('Verified',len(files),'entries',z.fp.seek(0,2),'bytes')

