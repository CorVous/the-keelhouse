import json,shutil,zipfile
from pathlib import Path
root=Path('Tools/Daywatch')
src=root/'Output'
dest=Path('Concepts/Keelhouse/Daywatch')
dest.mkdir(exist_ok=True)
items=[
 ('Inlet','The Gills · Inlet','The two paths wind through the same beds. At sunset, look for the blue rosettes behind the nearer red colony.'),
 ('Gills','The Gills · Fork','The high lip and the return shoal meet here. Try midnight to see the mineral bands in the stone.'),
 ('Forest','The Gills · High lip','The columns disappear into the vault. The open channel on the left runs alongside the walking route.'),
 ('Shore','The Gills · Shoal','The smallest colonies are down at your feet. The pale rims show up best at midnight.'),
 ('Hollow','The Gills · Hollow','A place to listen at the far end of the beds. Look up through the arches for the hanging chimes.'),
 ('Cape','Cape · Storm front','Watch the distant rain below the cloud, just off the end of the pier.'),
 ('West','Cape · Western sky','Look over the rails at sunset and again at last light.'),
 ('Moon','Cape · Straight up','At midnight the chalk moon crosses this patch of sky. Its pitted rim catches the sun.'),
 ('Sun','Cape · Sunward','The sun passes above the rail at high sun. The stars move across the same opening.'),
 ('Tide','Cape · Tide line','The far bank of clouds from just above the waves.'),
 ('Fleet','Keelhouse · Offshore','The shadow of the cranes against the sky gives the hull its silhouette after dark.'),
 ('Rise','Keelhouse · Eastern sky','See how the roof catches the first light from beyond the cranes.'),
 ('Crown','Keelhouse · Crown','The storm front stretches past the upper works. Compare the horizon at sunset and midnight.'),
 ('Kites','Keelhouse · Weather walk','From the upper deck the cloud tops are almost level with the walk.'),
 ('Harp','Salt Harp','Look back along the spine of the ship. The lamps trace the foot of the incline.'),
 ('Pier','Lockwater · Arrival','After dark the warm windows and the lights along the approach come into view.'),
 ('Quay','Lockwater · Quay','Compare the light on the nacre at dawn and sunset.'),
 ('Market','Quiet Market','An opening high in the roof lets you see the sky change above the stalls.'),
 ('Wash','The Lace','The lanterns keep their warm colour through the night.'),
 ('Sling','Listening Pool','A blue lamp below a suspended shell seen from the water.'),
 ('Sound','Trolley','The roof shields the carriage. Follow the change in light beyond the open side.'),
 ('Dive','Below the quay','A submerged view looking up towards the surface.')]
assert {r[0] for r in items}=={l.split('\t')[0] for l in (root/'Hero.tsv').read_text().splitlines()}
paths=['Index.html']
for key,title,summary in items:
 for stage in ['High','Afternoon','Sunset','Last','Night','Dawn']:
  image=src/stage/(key+'.jpg')
  assert image.stat().st_size>12000 and image.read_bytes()[-2:]==b'\xff\xd9',image
  name=stage+'-'+key+'.jpg'
  shutil.copyfile(image,dest/name)
  paths.append(name)
html=(root/'Guide.html').read_text(encoding='utf8').replace('@DATA@',json.dumps(items))
(dest/'Index.html').write_text(html,encoding='utf8')
with zipfile.ZipFile(dest/'Daywatch.zip','w')as z:
 for name in paths:z.write(dest/name,name)
with zipfile.ZipFile(dest/'Daywatch.zip')as z:assert not z.testzip()and len(z.namelist())==133
print(dest, (dest/'Daywatch.zip').stat().st_size)
