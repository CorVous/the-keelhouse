from pathlib import Path
import zipfile,json,shutil
base=Path(__file__).parent
D=base/'Output'
dest=base.parents[1]/'Concepts/Keelhouse/Water stairs'
dest.mkdir(exist_ok=True)
def table(path):return [r.split('\t')for r in (D/(path+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
for suffix in ['Tracks','Slopes']:
 assert all((D/(phase+suffix+'.tsv')).read_bytes()==(D/('Before'+suffix+'.tsv')).read_bytes()for phase in ['Final','Saved'])
assert len(table('Transition'))==624 and all(row[-1]=='True' for row in table('Transition'))
assert len(table('SavedPoint'))==13
assert all(row[-1]=='ok' for row in table('SavedTracks'))
slopes=[r for r in table('SavedSlopes')if float(r[1])==0]
points=table('Locations')
rows=[];files=[]
def add(key,title,note):
 id=str(len(rows)+1).zfill(2)
 for mode in ('High','Night'):
  for stage,folder in [('Start','Before'),('Saved','After')]:
   path=folder+'/'+mode+'/'+id+'.jpg'
   src=D/stage/mode/(key+'.jpg')
   assert src.stat().st_size>3000
   (dest/path).parent.mkdir(exist_ok=True,parents=True)
   shutil.copyfile(src,dest/path);files.append(path)
 rows.append([id,id+'   '+title,note])
for shot in [
 ('Post6','The north slip','Swim in toward the dial above Salt Harp. The lamp and ring stand on either side of the submerged ramp.'),
 ('Swim','Leaving the grading house','The high cap and lamp stand clear of the railing when you come back from the return pipes.'),
 ('Gauge','The tide staff','A brass cap keeps rain off the caged lens. Read the bands down to the waterline.'),
 ('Ring','The cork ring','A retaining hook passes over the top of the ring. The return line hangs on the back of the post.'),
 ('Low','Beneath the treads','The inclined beams tie together the projecting ends of the rail posts.'),
 ('Piles','Along the ramp','The two new piles carry the crossbeam, braces and the slope down to its lower edge.'),
 ('Step','On foot','The route changes from swimming to walking. Keep straight toward the high walk.'),
 ('Back','From the side','The striped posts are visible from either side of the stairs.')]:add(*shot)
for i,r in enumerate(points):
 if i!=6:add('Post'+str(i),r[0],f'The {r[0]} landing. The ramp runs {float(slopes[i][5]):.1f} m horizontally at a grade of {100*float(slopes[i][2]):.1f}%.')
with (dest/'Routes.tsv').open('w')as f:
 print('Exit','Lamp X','Lamp Y','Lamp Z','Ramp length XZ','Grade','Toe Y','Top Y','Walks','Handoffs',sep='\t',file=f)
 for p,r in zip(points,slopes):
  a=[t for t in table('SavedTracks')if t[0]==r[0]]
  b=[t for t in table('Transition')if t[0]==r[0]]
  assert len(a)==12 and len(b)==48
  print(*p[:4],r[5],r[2],r[3],r[4],len(a),len(b),sep='\t',file=f)
(dest/'Index.html').write_text((base/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
shutil.copyfile(base/'README.md',dest/'Notes.txt')
files+=['Index.html','Notes.txt','Routes.tsv']
archive=dest/'Water stairs.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:assert len(z.namelist())==83 and z.testzip()is None
print(len(rows),'stops',archive.stat().st_size,'bytes')
