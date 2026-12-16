from pathlib import Path
import csv,zipfile,json,shutil
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Drowned refrain'
dest.mkdir(exist_ok=True)
for d in ['Before','After']:(dest/d).mkdir(exist_ok=True)
def read(src):
 return list(csv.reader(src.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
rows=[]
files=[]
def add(folder,left,right,key,label,caption):
 name=str(len(rows)+1).zfill(2)
 for main,sub in [('Before',left),('After',right)]:
  f=folder/'Output'/sub/(key+'.jpg')
  path=main+'/'+name+'.jpg'
  assert f.stat().st_size>5000
  shutil.copyfile(f,dest/path);files.append(path)
 rows.append((name,label,caption))
from verify import audit,table,grid,D
audit('Saved')
for ext in ['Depth.tsv','Links.tsv','Lanes.tsv','Dive.txt','.bin']:
 assert (D/('Final'+ext)).read_bytes()==(D/('Saved'+ext)).read_bytes()
for key,title,note in [
 ('Bank','01   Beneath the path','Follow the timber pairs down to their bronze collars. The crossheads spread the weight of each span.'),
 ('Sky','02   Above the crossing','The high crowns and deck stay in place. This view checks the waterline from the path.'),
 ('Vault','03   The high arches','Look up from near the limit of the dive. The roots open under each trunk.'),
 ('Flight','04   The long crossing','Look for the transition from the outer arches toward the light shaft.'),
 ('Shoal','05   The western edge','Smaller trunks part into three legs. Some of the wider ones grow five.'),
 ('Shaft','06   Looking up','This camera is lower than the swimming limit, to show the shape of the deep shafts.'),
 ('Reeds','07   Through the centre','A closer look at the footholds and shell growth between the two walks.'),
 ('South','08   The far side','The legs bend toward the shelf. The small coloured cups sit high on the shoulders of the roots.'),
 ('Cross','09   The bend','The listening path threads through the forest toward the pool.'),
 ('Rib','10   The last span','The forked supports lead to the chamber. Other structures beyond the crossing are outside this pass.'),
 ('Seat','11   The listening pier','A stepped circular collar takes the weight of the seat over the deep water.'),
 ('Level','12   A glint of brass','From under the landing, look between the uprights for a small, warm shape.'),
 ('Flare','13   The other side','Approach the last arch from the west. The roots hide parts of the wheel from some angles.'),
 ('Window','14   The opening','The outer legs frame the wheel. There is room below it to swim through.'),
 ('Throat','15   The drowned refrain','The eight bells follow the opening of Forewake. Their lengths trace the rising and falling notes.'),
 ('Ring','16   Directly below','Look up from eleven metres below datum. A little pearl sits inside the cage at the centre.')]:
 add(here,'Before','Saved',key,title,note)
plot='<svg viewBox="0 0 864 816" width="100%" role="img" aria-label="Plan of the White Forest, foundations and boardwalks">'
def px(x):return (float(x)+350)*2
def pz(z):return (94-float(z))*2
for (x,z),y in grid.items():
 j=round(max(0,min(1,(-y-8)/85))*54)
 plot+=f'<rect x="{px(x)-4:.0f}" y="{pz(z)-4:.0f}" width="8.15" height="8.15" fill="rgb({41-j//2},{112-j},{118-j})"/>'
for i,x,y,z,r,d in table('SavedDepth'):
 plot+=f'<circle cx="{px(x):.1f}" cy="{pz(z):.1f}" r="1.75" fill="#a6e6d3"/>'
for i,x,y,z,d in table('SavedLinks'):
 plot+=f'<circle cx="{px(x):.1f}" cy="{pz(z):.1f}" r="1.25" fill="#ffeed2"/>'
lanes=table('SavedLanes')
for i,x,y,z,r,n,path in lanes:
 plot+=f'<circle cx="{px(x):.1f}" cy="{pz(z):.1f}" r="{2*float(r):.1f}" stroke-width="1.8" stroke="#ffc273" fill="#854c2033"><title>Tree {int(i)+1} · {n} legs · ({float(x):.1f}, {float(z):.1f})</title></circle>'
plot+='<path d="M30 766v9h100v-9" stroke="white" stroke-width="3" fill="none"/><text x="54" y="758" fill="white" font-size="17">50 m</text></svg>'
(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)).replace('@plot@',plot),encoding='utf-8')
with (dest/'Routes.tsv').open('w',encoding='utf-8')as f:
 f.write('Tree\tCentre X\tCentre Z\tMean radius\tLegs\tTwo clear passages in Unity XYZ\n')
 for i,x,y,z,r,n,path in lanes:f.write(f'{int(i)+1}\t{float(x):.2f}\t{float(z):.2f}\t{float(r):.2f}\t{n}\t{path}\n')
(dest/'Notes.txt').write_text("""THE DROWNED REFRAIN

Extract and open Index.html. Drag the slider to compare matched Unity
editor views. The arrow keys step through the sixteen camera positions.
Stop before view twelve to look for the hidden detail on your own.

The map shows the silt shelf on a four metre grid. A second shallow
intertidal layer covers part of the northern edge. The shafts extend
through it to the deeper bed. Mint points mark 405 footings, each tested
at sixteen perimeter positions. Pale points mark 617 bearing contacts
on the eleven main paths, two side branches, nine platforms and the
listening seat. The earlier rain seat carries its own crossing.

Each tree has a tested route between two openings. Unity swept an
upright capsule 70 cm across and 1.94 m tall. The test for the discovery
also checks the ascent from two metres below zero and a route of
22 one-metre moves to the space beneath the wheel. The 120 forest
controller walks matched their previous trajectories exactly.

The bells are a sculpture. They have no sound trigger. The geometry
uses the existing Foundry bronze material and vertex colours. The
18 groups use 196,812 triangles up close and 84,800 at distance.
The distant profiles also serve as colliders. The tree rim matches
at all 2,520 vertices.

Frame rate, actual swimming and comfort in a headset need in-client
testing. No world build or upload was made.
""",encoding='utf-8')
files+=['Notes.txt','Routes.tsv','Index.html']
archive=dest/'Drowned refrain.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:
 assert len(z.namelist())==35 and z.testzip()is None
print(len(rows),'pairs',archive.stat().st_size,'bytes')
