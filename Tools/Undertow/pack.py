from pathlib import Path
import csv,zipfile,json,shutil
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Lantern Brood'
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
water=[v[0]for v in read(here/'Views.tsv')]
first=['The sounding shell','South line','Tally','Fanfare','Lining']
for key in first+[k for k in water if k not in first]:
 note={
  'The sounding shell':'Just west of the third light. The ridged mouth opens onto a 27 m passage under the hall.',
  'South line':'Five rows of weighted lantern nets hang between the piles. Look for the small shells in each tier.',
  'Tally':'Three amber beads hang from the lamp under the third ramp. The post behind it leads to the boards.',
  'Fanfare':'The older colonies spread into the light from shaded hinges on the piles.',
  'Lining':'Look for an offering near the far end, past the opening on your right.',
  'Offering':'A tiny boat carries the first pearls of the season.',
  'From above':'The same water and skyline remain above the nursery.'
 }.get(key,'Drag the slider to compare this view before and after the nursery was installed.')
 add(here,'Before','Saved',key,key,note)
assert len(rows)==32
(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
(dest/'Notes.txt').write_text("""THE LANTERN BROOD    /    The Exchange, 16 December 2026

Extract the folder and open Index.html. The arrow keys change the view.
All 32 pairs use matched Unity editor cameras.

Swim forward looking down. Once submerged, look level to cruise.
Swim up or press Jump to return. Use the nearest lantern post to find
a sloping exit. Follow the central channel between the two halls.

4,554 sample positions were checked with a capsule 2.16 m tall and
0.76 m wide. The editor checked solid colliders and temporary copies
of the detailed new surfaces. These checks cover three channel depths,
both loops, the three shell vents, the through passage and approaches
to all six slips. The checks do not simulate player physics or a headset.
No upload or SDK bundle was made.
""",encoding='utf-8')
files+=['Notes.txt','Index.html']
with zipfile.ZipFile(dest/'Lantern Brood.zip','w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(dest/'Lantern Brood.zip')as z:
 assert len(z.namelist())==66 and z.testzip()is None
print(len(rows),'pairs,',(dest/'Lantern Brood.zip').stat().st_size,'bytes')
