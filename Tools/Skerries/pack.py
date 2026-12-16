from pathlib import Path
import json,zipfile,shutil
root=Path('Tools/Skerries')
src=root/'Output'
dest=Path('Concepts/Keelhouse/Strandlines')
dest.mkdir(exist_ok=True)
items=[
 ('Crown','Longweather from the crown','Follow the long ridge behind the stacks. Its snow line stands above the stacks of the Keelhouse.'),
 ('Lintel','The Old Animal','Two great mineral ribs rise out of a broken cape. The opening below them is a channel to the outer sea.'),
 ('West','Petrels','A line of broken rock extends from the coast. The tallest needles still shelter turf on their lower slopes.'),
 ('Sound','The open sound','Off the end of the pier the open sea remains in view. The split point marks the western side of the sound.'),
 ('Sill','The tide gate','Look between the two front stacks for the lower slopes of the far stair.'),
 ('Stair','The far stair','Older reef shelves stand above the present waterline. The pale breaks along the lower slopes mark the former shores.'),
 ('Loom','First landing','Look between the rigging for the sandy beach below the low island. A swimmer can climb ashore here and look back at the foundry.'),
 ('Chalk','Beyond the cape','The ribs sit to the left of the outer headland. At sunset the upper edges pick up the light from across the channel.'),
 ('Abreast','The comb','The lower cliffs stand in front of the snowfields. This is the sheltered side of the western channel.'),
 ('Prow','The split point','At sunset the low headland frames the last gap to open water.'),
 ('Pass','The eastern passage','The ship can approach the sea through a broad opening between the cape and the offshore terraces.'),
 ('Wake','The way out','Look straight out to sea. The rain is still visible across the centre of the passage.'),
 ('Gantry','Over the gantry','Look to the left of the stacks for a glimpse of the western peaks above the outer wall.'),
 ('Spit','Cracked teeth','From just outside the eastern wall the foothills overlap the ribs, hiding part of the channel.'),
 ('Whale','High on the vault','The roof slopes towards the sea. Look past the lifting gear toward both sides of the open sound.')]
paths=['Index.html']
def take(stage,key):
 image=src/stage/(key+'.jpg')
 assert image.stat().st_size>12000 and image.read_bytes()[-2:]==b'\xff\xd9'
 name=stage+'-'+key+'.jpg'
 shutil.copyfile(image,dest/name)
 paths.append(name)
 return name
for key,_,_ in items:
 for stage in ['Saved','Before','Sunset','Night']:take(stage,key)
extra=[]
for k,name in [('Back','Between the roots'),('Window','The return passage'),('Bay','Below the foundry'),('Lee','Petrels from the water'),('Bench','A beach below the tide gate'),('Return','Looking back to the yard')]:
 x=take('Saved',k)
 extra.append(f'<a href="{x}"><img loading="lazy" style="position:static;height:auto" src="{x}" alt="{name}">{name}</a>')
html=(root/'Pilot.html').read_text(encoding='utf8').replace('@DATA@',json.dumps(items)).replace('@NEAR@',''.join(extra))
(dest/'Index.html').write_text(html,encoding='utf8')
with zipfile.ZipFile(dest/'Strandlines.zip','w')as z:
 for name in paths:z.write(dest/name,name)
with zipfile.ZipFile(dest/'Strandlines.zip')as z:assert not z.testzip()and len(z.namelist())==67
print(dest,(dest/'Strandlines.zip').stat().st_size)
