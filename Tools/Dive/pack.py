from pathlib import Path
import csv,zipfile,json,shutil
here=Path(__file__).resolve().parent
deck=here.parent/'Winnow'
dest=here.parents[1]/'Concepts/Keelhouse/Under Lockwater'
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
first=['Old waterline','Below nursery','Market slip']
for key in first+[k for k in water if k not in first]:
 note='This camera sits 2.3 cm below the main waterline and above the old second layer. Drag the slider to reveal the swim ramp and piles below.' if key=='Old waterline' else 'The nursery and sling pools retain their own water. The continuous sea now meets their edges.' if ('nursery' in key.lower() or 'sling' in key.lower() or key=='Shared edge') else 'Look along the waterline and under the boards. Both cameras use the same position and aim in the Unity editor.'
 add(here,'Before','Saved',key,key,note)
views=[v[0]for v in read(deck/'Deck.tsv')]
for key in ['West return']+[k for k in views if k!='West return']:
 add(deck,'Old','Patch',key,'Distant mesh / '+key,'A deliberately close comparison of the distant board models. The striped treads and ring posts now survive the switch. The regular close model is unchanged.')
for key,count,near,far,saving,groups,patch in sorted(read(deck/'Output/Measured.tsv'),key=lambda r:-int(r[4])):
 add(deck,'Before','After',key,'Automatic / '+key,f'Unity selected {int(near):,} triangles before and {int(far):,} after. This comparison predates the surface fix and tests the automatic distance transitions.')
assert len(rows)==59
(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
(dest/'Notes.txt').write_text("""UNDER LOCKWATER    /    Local changes, 16 December 2026

Extract all files together and open Index.html. The first 16 pairs compare
water geometry. The next 12 force the distant versions of the Exchange
decks at close range. The last 31 use the automatic detail selection in
the editor and compare only the geometry work before the sea was updated.

Try swimming down between the Exchange piers. Move forward and look
down about 30 degrees. Stop and look around, then swim level. Swim up
or press Jump once to return. Move onto the red and ivory striped ramp.
SoundingLine allows 96 m in open water or 6 m in Trials. Solid surfaces
can stop you sooner. Looking down without moving does not initiate a dive.

The legacy floodplain renderer was disabled across 201,894 square metres.
The sea mesh now joins the two raised pools around 15,718 square metres
of water. The original pool shaders and the two local levels are preserved.
The saved mesh passed 763 coverage slices including the original dry opening.

Forty offline controller replays exercise several heights and time steps.
They use stand-ins for player movement and tracking. No client or headset
session was run. Confirm comfortable dive angles, treading in place,
resurfacing, changing avatar height and leaving via the steps in VRChat.
The camera counts measure submitted geometry, not player frame time.
No upload or SDK bundle was made.
""",encoding='utf-8')
files+=['Notes.txt','Index.html']
with zipfile.ZipFile(dest/'Under Lockwater.zip','w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(dest/'Under Lockwater.zip')as z:
 assert len(z.namelist())==120 and z.testzip()is None
print(len(rows),'pairs,',(dest/'Under Lockwater.zip').stat().st_size,'bytes')
