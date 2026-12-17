from pathlib import Path
import csv,zipfile,json,shutil
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Below Salt Harp'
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
D=here/'Output'
for ext,n in [('Links',1350),('Depth',438),('Lanes',7)]:
 f=D/('Saved'+ext+'.tsv')
 assert f.read_bytes()==(D/('Final'+ext+'.tsv')).read_bytes()
 table=read(f)
 assert len(table)==n
 if ext=='Depth':assert min(float(r[5])for r in table)>1.3
 else:assert all(r[-1].lower()=='ok'for r in table)
for key,title,caption in [
 ('Slip','Below the pier','Start at the north slip. The paired posts stand on crossbars and the short dark blocks at the right are the feet of the grading house.'),
 ('North','Across the north end','Look up to the shop floor. The overhead braces gather the load from thirty posts.'),
 ('Low','Under the boards','The change in colour marks the join between the timber and its cast socket.'),
 ('Sound','The south approach','The lower walks and the tall bridge take different routes through the water.'),
 ('Fan','Outer rim','The outer stockade curves back towards the Keelhouse. Follow the branching piers along its length.'),
 ('Crest','A long aisle','Look south under the high walk. Two rows of supports leave a channel down the centre.'),
 ('Sand','At depth','The shafts divide again as they approach the shelf. Their shoes extend into the silt.'),
 ('Basin','Above the pans','The grading house seen from the ferry walk. The water and the shop itself are unchanged.'),
 ('Diver','The gallery','Six feeds from the grading house meet a common pipe below the floor.'),
 ('Organ','The return','Sixteen flared mouths hang from the ring in pairs of different lengths.'),
 ('Mouth','Shellfish','Look around the collars for small colonies of shells.'),
 ('Under','Looking straight up','There is a clear line down through the middle to a depth of 85 metres.')]:
 add(here,'Before','Saved',key,f'{len(rows)+1:02}   '+title,caption)
(dest/'Routes.tsv').write_text('Sweep\tx0\ty0\tz0\tx1\ty1\tz1\tResult\n'+(D/'SavedLanes.tsv').read_text(encoding='utf-8-sig'),encoding='utf-8')
(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
shutil.copyfile(here/'README.md',dest/'Notes.txt')
files+=['Notes.txt','Routes.tsv','Index.html']
archive=dest/'Below Salt Harp.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:
 assert len(z.namelist())==27 and z.testzip()is None
print(len(rows),'pairs',archive.stat().st_size,'bytes')
