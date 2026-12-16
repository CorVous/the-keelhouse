"""Package the matched same-frame plates and the saved-scene recorder report."""
import json,zipfile
from verify import here,project,base,rows,summary
summary()
out=project/'Concepts/Keelhouse/Across'
out.mkdir(parents=True,exist_ok=True)
lookup={r[0]:list(map(int,r[1:6])) for r in rows('Report.tsv')[1:]}
labels=[
 ('Crossing','Across the shell beds'),('Bank','White Forest bend'),('Reef','Along the slings'),
 ('Lark','Lark · Facing north'),('Cape','Cape · The long rail'),('Intake','Intake · Looking south'),
 ('Harp','Salt Harp'),('Sound','Aboard Sound'),('North','Lockwater northbound'),
 ('Silk','Silk beds'),('Arc','Quiet Market'),('Canal','The canal edge'),('Below','Beneath the Exchange'),
 ('West','From the western walk'),('Tide','First Soil from the water'),('Orchard','Above the orchard'),
 ('Island','First Soil · Crown'),('Overlook','Western beds'),('Branch','The outer spits'),
 ('Town','Lockwater from above'),('Waterline','The low crossing'),('Glass','From the long channel'),
 ('Spur','The approach to the town'),('Homes','The family table')]
assert set(lookup)==set(k for k,_ in labels)
items={}
cards=[]
for k,name in labels:
    a,b,saved,count,pixels=lookup[k]
    assert a-b==saved and saved>=0
    cards.append([k,name,a,b,count,pixels])
    for old,label in [('Near','Before'),('Far','After')]:
        file=base/'Trial'/(old+k+'.jpg')
        contents=file.read_bytes()
        assert contents.startswith(b'\xff\xd8') and contents.endswith(b'\xff\xd9')
        items[label+'/'+k+'.jpg']=contents
items['Index.html']=(here/'Viewer.html').read_text(encoding='utf-8').replace('PHOTO_DATA',json.dumps(cards,ensure_ascii=False)).encode('utf-8')
items['Counts.tsv']=(base/'Report.tsv').read_bytes()
items['Views.tsv']=(here/'Views.tsv').read_bytes()
items['Notes.md']=(here/'README.md').read_bytes()
archive=out/'Across.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED,compresslevel=4)as z:
    for key,data in items.items():
        target=out/key
        target.parent.mkdir(exist_ok=True)
        target.write_bytes(data)
        z.writestr(key,data)
with zipfile.ZipFile(archive)as z:
    assert z.testzip()is None and all(z.read(k)==data for k,data in items.items())
print(len(items),'files checked',archive.stat().st_size,'bytes')
