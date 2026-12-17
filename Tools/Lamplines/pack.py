from pathlib import Path
from shutil import copyfile
from zipfile import ZipFile, ZIP_DEFLATED
import json
out=Path('Tools/Lamplines/Output/Bound')
dest=Path('Concepts/Keelhouse/Lamp light')
dest.mkdir(exist_ok=True,parents=True)
views=[
 ('Porch','Watch room','The board above the counter lights the right side of the sphere. Look for amber along its edge.'),
 ('Blue','Hanging shells','A cyan lantern hangs over the water. Check its colour on a friend passing under the rigging.'),
 ('BlueWest','Upper sling','The second blue lamp sits high on the frame. Compare the side of the sphere facing the lamp to its far side.'),
 ('Orchard','Orchard walk','The lantern is below the sphere. Look for warm light on its lower half.'),
 ('Crossing','Guard rail','The smaller lantern leaves a more subdued trace along this crossing.'),
 ('Quay','Quay turn','The lamp at the bend catches the lower edge of the sphere.'),
 ('Harp','Salt Harp','Open sky and no nearby lamp. Check that the approach retains its cooler light.'),
 ('Sea','Below the surface','Underwater, red light fades first. The camera is five metres below the surface.')]
files=[]
for key,title,caption in views:
    for time in ('High','Night'):
        for v in ('Raw','Field'):
            name=time+v+key+'.jpg'
            copyfile(out/(time+v)/(key+'.jpg'),dest/name)
            files.append(name)
for name in ['LightsHit.tsv','ReviewLamps.tsv']:
    copyfile(out/name,dest/name)
    files.append(name)
page=Path('Tools/Lamplines/Gallery.html').read_text(encoding='utf8').replace('@VIEWS@',json.dumps(views,ensure_ascii=False))
(dest/'Index.html').write_text(page,encoding='utf8')
files.append('Index.html')
archive=dest/'Lamp light.zip'
with ZipFile(archive,'w',ZIP_DEFLATED) as z:
    for name in files:
        z.write(dest/name,name)
with ZipFile(archive) as z:
    assert z.testzip() is None and z.namelist()==files and len(files)==35
print(archive,archive.stat().st_size)
