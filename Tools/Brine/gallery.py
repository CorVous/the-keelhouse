"""Produce a portable viewer using the matched renders from the selected trial."""
from verify import rows,here,saved,before
import json,zipfile
source=here/'Output'
out=here.parents[1]/'Concepts/Keelhouse/Brine'
labels=['From Salt Harp','East swimming steps','West swimming steps','Tide fork','The lower beds','Through the fronds','Return to the walk','The western table','Along the crest','Over the water','West ridge','Eastern basin','The south road','From Intake','The far crossing','Through the vault']
pixels={r[0]:int(r[2]) for r in rows('Selected/Pixels')if r[1]=='High'}
cards=[]
items={}
for (k,_,close,far,n),title in zip(saved,labels,strict=True):
    cards.append([k,title,before[k],int(n),int(close)+int(far),pixels[k]])
    for phase,dirname in [('Before','Before'),('High','After')]:
        data=(source/'Selected'/phase/(k+'.jpg')).read_bytes()
        assert data[:2]==b'\xff\xd8' and data[-2:]==b'\xff\xd9'
        items[dirname+'/'+k+'.jpg']=data
viewer=(here.parent/'Range/Viewer.html').read_text(encoding='utf8')
viewer=viewer.replace('ACROSS','BRINE').replace('Across ·','Brine ·').replace('Original triangles','Original fan triangles').replace('Saved scene','Revised fan triangles').replace('New distance meshes in view','Plant renderers after').replace('Counts come from separate surveys of the original and saved scenes.','The counts cover the sea fan beds alone. The saved scene matched every trial count.')
items['Index.html']=viewer.replace('PHOTO_DATA',json.dumps(cards,ensure_ascii=False)).encode()
items['Notes.md']=(here/'README.md').read_bytes()
items['Views.tsv']=(here/'Views.tsv').read_bytes()
for path in ['Selected/Stats','Selected/Pixels','Selected/Times','Wide/Stats','Wide/Pixels','Saved/Bounds','Saved/Stats']:
    items[path.replace('/',' ')+'.tsv']=(source/(path+'.tsv')).read_bytes()
out.mkdir(exist_ok=True)
archive=out/'Brine.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED,compresslevel=4)as z:
    for k,v in items.items():
        p=out/k
        p.parent.mkdir(exist_ok=True)
        p.write_bytes(v)
        z.writestr(k,v)
with zipfile.ZipFile(archive)as z:
    assert z.testzip()is None and all(z.read(k)==v for k,v in items.items())
print(len(items),'files',archive.stat().st_size,'bytes verified')
