from pathlib import Path
import csv,zipfile,json,shutil
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Holdfast'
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
 ('Garden','01   In the shallows','The silt shelf rises towards the Young Bank. Here each limb can take root separately.'),
 ('Banks','02   Between the wharves','Move the slider across the old cut ends of the pier timbers. The green collars show the joints.'),
 ('Wells','03   Out over the slope','Near the sounding run, shell roots gather into a broad fluted trunk.'),
 ('Arch','04   The window','Each growing bed has at least one clear opening for a swimmer.'),
 ('Fork','05   The tuning crane','A fluted drum below the white plinth takes the weight of the tuning fork.'),
 ('Market','06   The old beds','The first cultivated shells have irregular feet. Each leg meets the bottom edge of an existing shell.'),
 ('Pool','07   Beneath the gallery','The larger legs follow the scalloped rim of the bath. Two rows of smaller piles support the gallery.'),
 ('Dyer','08   The linen house','A row of deep green piles carries the outer workshop.'),
 ('Rail','09   Six rungs','The rails under the bathing steps are tied together. Look for the little cups below the brass joints.'),
 ('Swim','10   At the striped sleeve','Compare the space behind the striped post, looking towards the old part of town.'),
 ('Eye','11   Secret · The lost dial','A spiral of glazed chambers lies below the bath. Eight lights mark the rim.'),
 ('Cairn','12   Secret · The pearl','Thirty-nine brass dividers count out a growing spiral. A single pearl sits above its centre.')]:
 add(here,'Before','Saved',key,title,note)
plot='<svg viewBox="0 0 888 676" width="100%" role="img" aria-label="Map of the shelf and foundations">'
def px(x):return (float(x)-70)*3
def pz(z):return (166-float(z))*3
for (x,z),y in grid.items():
 j=round(max(0,min(1,(-y-6)/55))*50)
 plot+=f'<rect x="{px(x)-6:.0f}" y="{pz(z)-6:.0f}" width="12.2" height="12.2" fill="rgb({45-j//2},{111-j},{116-j})"/>'
for i,x,y,z,r,d in table('SavedDepth'):
 plot+=f'<circle cx="{px(x):.1f}" cy="{pz(z):.1f}" r="1.5" fill="#a6e6d3"/>'
lanes=table('SavedLanes')
for i,x,y,z,depth,n,path in lanes:
 plot+=f'<circle cx="{px(x):.1f}" cy="{pz(z):.1f}" r="{24 if i=="191"else 13}" stroke-width="2.7" stroke="#ffc273" fill="#854c2033"><title>({float(x):.1f}, {float(z):.1f}) · {float(depth):.1f} m below datum</title></circle>'
plot+='<path d="M30 609v9h150v-9" stroke="white" stroke-width="3" fill="none"/><text x="85" y="607" fill="white" font-size="17">50 m</text></svg>'
(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)).replace('@plot@',plot),encoding='utf-8')
with (dest/'Routes.tsv').open('w',encoding='utf-8')as f:
 f.write('Centre X\tCentre Z\tShelf depth below zero (m)\tRoots\tClear line in Unity XYZ\n')
 for i,x,y,z,depth,n,path in lanes:f.write(f'{float(x):.2f}\t{float(z):.2f}\t{float(depth):.2f}\t{n}\t{path}\n')
(dest/'Notes.txt').write_text("""BENEATH THE WHITE BEDS

Extract the folder and open Index.html. Slide across matched Unity editor
views, or use the Before and After controls. The final two images show
a discovery under the baths. Skip them to keep the surprise.

The plan uses shelf raycasts on a 4 m grid. The 757 footing locations
have eight perimeter samples each. At the shallowest sample, the bottom
of the footing is more than half a metre below the local seabed.
990 upper bearing points were checked for nearby foundation geometry.

Routes.tsv lists one clear straight swim beneath each of the 29 shells.
Unity swept a vertical capsule 70 cm across and 1.94 m tall. A second
test connected the water beyond the return ramp to the hidden chamber
in 33 one-metre moves. All 264 controller walks from the Conch Baths
comparison produced identical trajectories with the new geometry.

There are nine groups. The full set has 262,690 triangles. The distant
profiles use 50,434 and share geometry with the colliders. The new work
uses the existing Foundry bronze material and vertex colours.

Frame rate, actual swimming and comfort in a headset need in-client
testing. No world build or upload was made.
""",encoding='utf-8')
files+=['Notes.txt','Routes.tsv','Index.html']
archive=dest/'Holdfast.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:
 assert len(z.namelist())==27 and z.testzip()is None
print(len(rows),'pairs',archive.stat().st_size,'bytes')
