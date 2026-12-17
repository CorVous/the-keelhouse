from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
from shutil import copyfile
import json
root=Path('Tools/Bluewater')
out=root/'Output'
dest=Path('Concepts/Keelhouse/Blue water')
dest.mkdir(exist_ok=True,parents=True)
views=[
 ['Reach','Open sea','The white strip at the right was sky. A stretch of distant coast filled the left side.'],
 ['Salt','Under Salt Harp','The nearest piles retain their grain. Farther along, look for the reef where the old view formed a pale wall.'],
 ['Deep','The drop','At 42 metres down, watch the transition between the darker depths and the reflection overhead.'],
 ['Gate','From the tide gate','Looking back from the ferry route, the long row of underwater piles once picked up atmospheric haze.'],
 ['Surface','Just submerged','The camera is only 25 centimetres below the still water level.'],
 ['Beach','The coast','Look along the right edge of the bank, where the beach falls into open water.'],
 ['Below','Under the viaduct','Look between the piers and follow the light towards the next bay.'],
 ['Pier','Lockwater','Check how the bottom and timber supports meet at the edge of the shallow basin.'],
 ['Roots','White roots','Near the waterline, the pale supports still catch light from overhead.'],
 ['Gallery','Pressure gallery','A dry passage below sea level. The water treatment should stay outside the glass.'],
 ['Shelf','On the shelf','Down by the foot of the supports, the silt texture and contact marks remain visible.'],
 ['Outside','Offshore','The steep far bank meets the light reflected from the surface.'],
 ['Dive','Looking up','The light through the rippling surface comes from the existing Mochie water material.'],
 ['Cape','On the cape','Above-water control looking out to sea.'],
 ['Over','Back above water','The same open-sea bearing, this time looking along the waves.'],
 ['Bank','Town from above','The elevated bank is another above-water check.']]
assert {v[0] for v in views}=={s.split('\t')[0] for s in (root/'Views.tsv').read_text().splitlines()}
files=[]
for k,_,_ in views:
    for stage,times in [('Before',['High','Night']),('Saved',['High','Afternoon','Sunset','Last','Night','Dawn'])]:
        for time in times:
            file=stage+time+k+'.jpg'
            copyfile(out/stage/time/(k+'.jpg'),dest/file)
            files.append(file)
for f in ['Horizon.tsv','Views.tsv']:
    copyfile((out if f=='Horizon.tsv' else root)/f,dest/f)
    files.append(f)
page=(root/'Gallery.html').read_text(encoding='utf8').replace('@VIEWS@',json.dumps(views,ensure_ascii=False))
(dest/'Index.html').write_text(page,encoding='utf8')
files.append('Index.html')
with ZipFile(dest/'Blue water.zip','w',ZIP_DEFLATED) as z:
    for file in files:
        z.write(dest/file,file)
with ZipFile(dest/'Blue water.zip') as z:
    assert z.namelist()==files and len(files)==131 and z.testzip() is None
print(len(files),(dest/'Blue water.zip').stat().st_size)
