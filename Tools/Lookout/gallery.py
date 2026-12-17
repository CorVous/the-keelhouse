from pathlib import Path
import json,zipfile,shutil
base=Path(__file__).parent
D=base/'Output'
dest=base.parents[1]/'Concepts/Keelhouse/The long water'
(dest/'Views').mkdir(exist_ok=True,parents=True)
def table(f):return dict((a,b)for a,*b in (q.split('\t') for q in f.read_text(encoding='utf-8-sig').splitlines()if q))
views=table(base/'Views.tsv')
counts=table(D/'Counts.tsv')
rows=[]
files=['Index.html','Notes.txt','Counts.tsv','Times.tsv']
for k,title,note in [
 ('PHeights','The salt beds','The outer beds fan out from the end of the Keelhouse. The straight crossing and the lower forks meet just below the red roof.'),
 ('HighTide','From the sea','Look for the rim of the pans against the foot of the great door.'),
 ('Harp','The straight crossing','The high rail frames the door. The lower timber walks turn away on both sides.'),
 ('PCrest','Over the shed','Look down the length of the roof. The posts repeat the curve of the working edge.'),
 ('PDike','The two halves','A higher view back toward the mouth of the channel.'),
 ('FromDrying','Leaving the changing bench','The turn beside the handrail points back toward the islands in the pans.'),
 ('PDusk','At water level','The low salt fans almost hide the next platform.'),
 ('PEast','Under the handrail','From a short swimmer’s eye level the little walkway becomes a wall of timber.'),
 ('Arc','Under the arches','The space narrows to a single warm aisle beside the water.'),
 ('Canal','End of the boards','Follow the line of orange growth along the far side of the channel.'),
 ('Below','Below Lockwater','The submerged trunks carry on below the visible waterline.'),
 ('West','Among the white trunks','Look up into the gap where the branches meet.'),
 ('Bank','Across the nursery','Trace the route by the line of sunlit boards between the roots.'),
 ('Island','First Soil','A planted island takes up one patch of open water under the roof.'),
 ('Tide','The long interior','The far bank sits below the roof trusses. The rails at right give a measure of the distance.'),
 ('Rain','The catchment','Follow the fork in the flooded beds toward the roofs along the wall.'),
 ('Spill','At the reed beds','The reeds sit in timber frames with water between the rows.'),
 ('Overcast','Over the track','The red braces lead past the roofs along the right side of the channel.'),
 ('RainFromSea','The red growth','From the landing the coloured branches stand out against the pale industrial spans.'),
 ('Lark','Back to Lark','One last look along the high crossing toward the White Forest.')]:
 a=counts[k]
 rows.append([k,title,note,'  /  '.join(str(round(float(x),1))for x in views[k][:3]),int(a[1]),int(a[2])])
 file='Views/'+k+'.jpg';shutil.copyfile(D/'After'/(k+'.jpg'),dest/file);files.append(file)
(dest/'Index.html').write_text((base/'Index.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
shutil.copyfile(base/'README.md',dest/'Notes.txt')
for file in files[2:4]:shutil.copyfile(D/file,dest/file)
archive=dest/'The long water.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for file in files:z.write(dest/file,file)
with zipfile.ZipFile(archive)as z:assert len(z.namelist())==24 and z.testzip()is None
print(archive,archive.stat().st_size)
