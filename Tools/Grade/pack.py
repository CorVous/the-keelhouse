from pathlib import Path
import csv,zipfile,json,shutil
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Quay boards'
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
for key,note in [
 ('Quiet','Look just below the two rail ends. The boardwalk now meets the curve of Quiet quay.'),
 ('Spore','The straight edge of the green sill takes the full width of the first board.'),
 ('Rookery','A side view of the sill. The short drop from the quay is now spread over the timber behind you.'),
 ('Inlet','On the way to Coils, the fasteners sit outside the walking surface used by the controller.'),
 ('Strand','This last drum and the whole approach were built as one object. The boards end at the rim.'),
 ('From below','From under the walk you can see the depth of the apron and the existing carrying beams.'),
 ('Sorting','A low crossing by the sorting pans. The edge follows the drum even at an angle.'),
 ('Winnowing','Look toward the first boards of the descent. The rise eases into the level landing.'),
 ('Flume','Watch the worktable move away from the edge of the approach on the left.'),
 ('Quiet slip','The return ramp pivots around its submerged end. The post clears the side of the boardwalk.'),
 ('By the ladder','Both ways out of Quiet quay, from walking height. The railing follows the swim ramp.'),
 ('West corner','At Flume, the instruments and table moved together by 46 cm to give the outside lane more space.')]:
 add(here,'Original','Saved',key,key,note)
assert len(rows)==12
(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
(dest/'Notes.txt').write_text("""FIRST SOIL    /    THE QUAY BOARDS    /    16 DEC 2026

Extract this folder and open Index.html. Use the arrows to switch views.
Drag the slider across each matched pair of local Unity editor captures.

The western beds have 36 timber approaches to 13 round landings.
The new boards ease into the grade over 2.46 to 6.41 metres. The
eight striped returns have level contact at the top. Quiet’s ramp
pivots around the submerged joint and the Flume worktable moves 46 cm.

Each controller followed the centre and two outside lanes, out and
back. Body heights were 1.13 m and 1.85 m. Each target increment was
at most 48 mm. The highest vertical movement over one increment on
the 432 landing runs fell from 40.9 to 8.2 mm, including the climb.
The largest change between consecutive vertical movements fell from
38.9 to 2.1 mm. Two original runs stopped at the worktable. All 432
now pass. The original maximum uses only positions reached.

The 284 longer walks and 96 swim ramp approaches also passed. Some
changes in slope remain on those routes. The swim ramp checks stop
78 cm below water, with Quiet measured relative to its new alignment.
They do not simulate swimming. Test comfort and turning in a headset.

No VRChat build or upload was made.
""",encoding='utf-8')
files+=['Notes.txt','Index.html']
with zipfile.ZipFile(dest/'Quay boards.zip','w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(dest/'Quay boards.zip')as z:
 assert len(z.namelist())==26 and z.testzip()is None
print(len(rows),'pairs,',(dest/'Quay boards.zip').stat().st_size,'bytes')
